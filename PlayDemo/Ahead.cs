using System.Collections.Concurrent;
using Portraits;

namespace PlayDemo;

/// <summary>
/// The pictures made ahead of time (docs/plans/pictures-ahead.md): while the player reads and
/// decides, the host makes the picture it is likely to want next, so that it is stored when it
/// is asked for. There is no queue. One picture is in flight at most, the host is asked for the
/// most wanted one each time (<see cref="PlayHost.Wish"/>), from where the player is then, and
/// the picture in flight is dropped as soon as the player asks ComfyUI for something itself
/// (<see cref="YieldAsync"/>): the player never waits behind a picture it did not ask for.
/// A full-body picture is one more wish, right after the portrait it is made from
/// (docs/plans/sheet-pictures.md): still one picture at a time.
/// </summary>
public sealed class Ahead : BackgroundService
{
    /// <summary>The setting that turns the pictures ahead off: <c>PICTURES_AHEAD=false</c>.</summary>
    public const string Variable = "PICTURES_AHEAD";

    /// <summary>How long nothing is made ahead after the player was served: a talk comes in runs. A first value.</summary>
    public static readonly TimeSpan Quiet = TimeSpan.FromSeconds(3);

    /// <summary>The pause after a picture was made ahead, before the next is made: ComfyUI gets a breath between pictures. A first value.</summary>
    public static readonly TimeSpan Pause = TimeSpan.FromSeconds(2);

    /// <summary>How long nothing is tried after ComfyUI did not answer or could not run a workflow.</summary>
    public static readonly TimeSpan Away = TimeSpan.FromMinutes(1);

    private readonly PlayHost _host;
    private readonly PictureStore _pictures;
    private readonly ILogger<Ahead> _log;
    private readonly SemaphoreSlim _signal = new(0);
    private readonly object _gate = new();
    // The files of the pictures that are there, and of those that failed: neither is wished again while the host runs.
    private readonly ConcurrentDictionary<string, bool> _done = new();
    private readonly ConcurrentDictionary<string, bool> _failed = new();
    private int _holds;
    private DateTime _notBefore = DateTime.MinValue;
    private CancellationTokenSource? _flight;
    private Task _landed = Task.CompletedTask;
    private volatile Wish? _making;
    private volatile string? _why;

    public Ahead(PlayHost host, PictureStore pictures, IConfiguration configuration, ILogger<Ahead> log)
    {
        (_host, _pictures, _log) = (host, pictures, log);
        On = !string.Equals(configuration[Variable], "false", StringComparison.OrdinalIgnoreCase);
        if (On) host.Acted += Signal;
    }

    /// <summary>Whether pictures are made ahead at all.</summary>
    public bool On { get; }

    /// <summary>Why nothing is made ahead now though it is on: ComfyUI is away. Null while it works.</summary>
    public string? Why => _why;

    /// <summary>What is being made now, for a log or a view. Null where nothing is.</summary>
    public string? Making => _making?.Label;

    /// <summary>Whether the picture in a file is being made or will be, as far as is known: it is on, ComfyUI is there, and the picture has not failed.</summary>
    public bool Pending(string file) => On && _why is null && !_failed.ContainsKey(file);

    /// <summary>
    /// The player asks ComfyUI for something: the picture in flight is dropped, and nothing is
    /// made ahead until the hold is disposed and a quiet time has passed. The dropped picture
    /// is wished again later.
    /// </summary>
    public async Task<IDisposable> YieldAsync()
    {
        if (!On) return new Hold(null);
        Task landed;
        lock (_gate)
        {
            _holds++;
            _flight?.Cancel();
            landed = _landed;
        }
        await landed;
        return new Hold(this);
    }

    private sealed class Hold(Ahead? ahead) : IDisposable
    {
        private Ahead? _ahead = ahead;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _ahead, null) is not { } ahead) return;
            lock (ahead._gate)
            {
                ahead._holds--;
                ahead._notBefore = DateTime.UtcNow + Quiet;
            }
            // What the player asked for may be a picture that was wished: it is there now.
            ahead.Signal();
        }
    }

    private void Signal()
    {
        if (_signal.CurrentCount == 0) _signal.Release();
    }

    private enum Turn { Made, Nothing, Held }

    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        if (!On) return;
        // Not on the thread that starts the host.
        await Task.Yield();
        while (!stop.IsCancellationRequested)
        {
            try
            {
                switch (await OneAsync(stop))
                {
                    // Nothing is wanted: until the player acts.
                    case Turn.Nothing: await _signal.WaitAsync(stop); break;
                    case Turn.Held: await Task.Delay(500, stop); break;
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested)
            {
                return;
            }
            catch (Exception e)
            {
                // A wish must never take the host down.
                _log.LogWarning(e, "The pictures ahead failed and wait.");
                lock (_gate) _notBefore = DateTime.UtcNow + Away;
            }
        }
    }

    /// <summary>Makes the picture that is wanted most, where one is wanted and nothing holds it.</summary>
    private async Task<Turn> OneAsync(CancellationToken stop)
    {
        lock (_gate)
            if (_holds > 0 || DateTime.UtcNow < _notBefore) return Turn.Held;

        var wish = _host.Wish(_pictures, file => _done.ContainsKey(file) || _failed.ContainsKey(file));
        if (wish is null) return Turn.Nothing;

        using var flight = CancellationTokenSource.CreateLinkedTokenSource(stop);
        var landed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lock (_gate)
        {
            if (_holds > 0) return Turn.Held;
            (_flight, _landed) = (flight, landed.Task);
        }
        try
        {
            // A picture that must be made does not stand behind the work of somebody else on the machine.
            if (!File.Exists(wish.File) && await _pictures.Comfy.QueuedAsync(flight.Token) > 0) return Turn.Held;
            _making = wish;
            var made = !File.Exists(wish.File);
            await wish.Make(_pictures, flight.Token);
            // Only a picture that was made pauses the next: one that was stored already took nothing of ComfyUI.
            if (made) lock (_gate) if (_notBefore < DateTime.UtcNow + Pause) _notBefore = DateTime.UtcNow + Pause;
            _done[wish.File] = true;
            _why = null;
            return Turn.Made;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException) when (flight.IsCancellationRequested)
        {
            // The player came first: the picture is wished again later.
            return Turn.Held;
        }
        catch (Exception e) when (e is PictureUnavailableException or HttpRequestException or OperationCanceledException)
        {
            // ComfyUI is away, or lacks what the workflow needs.
            _why = e is PictureUnavailableException ? e.Message : $"ComfyUI does not answer at {_pictures.Comfy.Address}.";
            lock (_gate) _notBefore = DateTime.UtcNow + Away;
            return Turn.Held;
        }
        catch (Exception e) when (e is InvalidOperationException or TimeoutException or IOException)
        {
            _log.LogWarning("No picture ahead of {Label}: {Message}", wish.Label, e.Message);
            _failed[wish.File] = true;
            return Turn.Made;
        }
        finally
        {
            _making = null;
            lock (_gate) (_flight, _landed) = (null, Task.CompletedTask);
            landed.SetResult();
        }
    }
}
