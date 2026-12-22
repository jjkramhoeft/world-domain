namespace PlayDemo;

/// <summary>Something that stands in a settlement or its land: a drawing, and whether smoke rises from it.</summary>
internal sealed record Item(string Id, HouseModel Model, bool Smoke = false)
{
    public double Width => Model.Right - Model.Left;
}

/// <summary>An item on the ground, in the units of the houses: X to the right, Z away from the viewer. The square of the settlement is at 0, 0.</summary>
internal readonly record struct Standing(Item Item, double X, double Z);

/// <summary>A road on the ground: its middle line and its width.</summary>
internal sealed record Road(double Width, bool Main, IReadOnlyList<(double X, double Z)> Way);

/// <summary>A house to find a plot for. It is drawn once its plot says which way it turns.</summary>
internal sealed record Tenant(Func<int, Item> Draw, int Variant);

/// <summary>
/// The camera (docs/plans/skyline-and-way-rose.md, "How a settlement is laid out"): what is farther away
/// is smaller and nearer to the horizon, and all that runs away from the viewer runs to one point of it.
/// </summary>
/// <param name="High">How high the eye is over the ground, in the units of the houses.</param>
/// <param name="Far">How far the square of the settlement is from the eye.</param>
/// <param name="Middle">Where the middle of the settlement is on the picture, from left to right.</param>
internal readonly record struct View(double High, double Far, double Middle)
{
    /// <summary>The height of the horizon on the picture, and the length of the lens. The houses are drawn as seen from 22° above, which is what this lens sees a little below the middle of the picture.</summary>
    public const double Vanish = 118, Lens = 560;

    public double ScaleAt(double z) => Lens / Math.Max(1, z + Far);

    public (double X, double Y) On(double x, double z)
    {
        var s = ScaleAt(z);
        return (Middle + x * s, Vanish + High * s);
    }

    /// <summary>The point of the ground that is seen at a point of the picture under the horizon.</summary>
    public (double X, double Z) Under(double x, double y)
    {
        var s = (y - Vanish) / High;
        return ((x - Middle) / s, Lens / s - Far);
    }

    /// <summary>The nearest view of the plan that holds all of it between two heights of the picture and its sides.</summary>
    public static View Of(TownPlan plan, double width, double back, double front, double margin)
    {
        var best = new View(1, 1, width / 2);
        var most = 0.0;
        foreach (var y in (double[])[370, 355, 340, 325, 310, 295, 280])
            for (var scale = 1.8; scale > Math.Max(0.12, most); scale -= 0.01)
            {
                var view = new View((y - Vanish) / scale, Lens / scale, width / 2);
                if (plan.Near + view.Far < 60 || view.On(0, plan.Near).Y > front || view.On(0, plan.Rear).Y < back) continue;
                double left = 0, right = 0;
                foreach (var at in plan.Built)
                {
                    var s = view.ScaleAt(at.Z);
                    left = Math.Min(left, (at.X + at.Item.Model.Left) * s);
                    right = Math.Max(right, (at.X + at.Item.Model.Right) * s);
                }
                if (right - left > width - 2 * margin) continue;
                (best, most) = (view with { Middle = Math.Clamp(width / 2, margin - left, width - margin - right) }, scale);
                break;
            }
        return best;
    }
}

/// <summary>
/// The ground plan of a settlement: a square with the temples behind it, streets from side to side with the
/// houses along their far side, and avenues between the blocks that run away from the viewer. The plan is a
/// grid whose lines are bent (<see cref="Bent"/>), so that no street is straight. It is drawing only.
/// </summary>
internal sealed class TownPlan
{
    /// <summary>From one row of houses to the next, from the middle of a row to its street, from one avenue to the next, and how wide the streets are.</summary>
    public const double RowStep = 126, ToStreet = 49, BlockStep = 240, Street = 14, Avenue = 20;

    private readonly double _a, _b;
    private readonly HashSet<(int Row, int Column)> _used = [];

    /// <summary>A stretch of ground for houses along a street. The columns are counted from the middle; before the square the main road divides the middle one.</summary>
    internal readonly record struct Block(int Row, int Column, double From, double To)
    {
        public double V => Row * RowStep;
    }

    public List<Standing> Built { get; } = [];
    public List<Road> Roads { get; } = [];
    public List<Block> Blocks { get; } = [];

    /// <summary>Half the width of the square with its block.</summary>
    public double Square { get; }

    /// <summary>The nearest and the farthest ground of the settlement.</summary>
    public double Near { get; private set; }
    public double Rear { get; private set; }

    public TownPlan(IReadOnlyList<Item> temples, IReadOnlyList<Item> shrines, List<Tenant> tenants, bool town, bool sea, Vary vary)
    {
        (_a, _b) = (vary.Next() * 6, vary.Next() * 6);
        Square = Math.Max(town ? 158 : 92, temples.Sum(t => t.Width) / 2 + 12 * temples.Count + Avenue / 2);

        // The temples side by side behind the square, and the shrines on its sides.
        var x = -temples.Sum(t => t.Width) / 2 - 12 * (temples.Count - 1);
        foreach (var temple in temples) { Stand(temple, x + temple.Width / 2, RowStep + 6); x += temple.Width + 24; }
        for (var i = 0; i < shrines.Count; i++) Stand(shrines[i], (i % 2 == 0 ? -1 : 1) * (Square - 44 - i / 2 * 50), 26 - i / 2 * 4);

        // The houses fill the blocks from the square outwards. More rows lie behind the square than before it, where they would hide it.
        var waiting = new List<Tenant>(tenants);
        var many = (int)Math.Ceiling(Math.Sqrt(tenants.Count)) + 3;
        var blocks = new List<(Block Block, double From)>();
        for (var row = -many; row <= many; row++)
            for (var column = -many; column <= many; column++)
            {
                if (column == 0)
                {
                    if (row == 0 || (temples.Count > 0 && row is 1 or 2)) continue;
                    if (row > 0) Add(row, 0, -Square + Avenue / 2, Square - Avenue / 2);
                    else { Add(row, 0, -Square + Avenue / 2, -Avenue * 0.8); Add(row, 0, Avenue * 0.8, Square - Avenue / 2); }
                    continue;
                }
                var side = Math.Sign(column);
                double near = Square + (Math.Abs(column) - 1) * BlockStep + Avenue / 2, end = near + BlockStep - Avenue;
                Add(row, column, side > 0 ? near : -end, side > 0 ? end : -near);
            }
        void Add(int row, int column, double from, double to) => blocks.Add((new(row, column, from, to), 
            // The picture is wider the farther away: so are the rows.
            Math.Sqrt(Math.Pow((from + to) / 2 / (row > 0 ? 1.45 + row * 0.13 : 1.25), 2) + Math.Pow(row > 0 ? (row - 0.4) * RowStep * 0.72 : row * RowStep * (sea ? 1.9 : 1.45), 2)) + vary.Next() * 46));
        foreach (var (block, _) in blocks.OrderBy(b => b.From))
        {
            if (waiting.Count == 0) break;
            Fill(block, waiting, tenants.Count < 12 ? 2 : tenants.Count < 30 ? 3 : 9, vary);
        }
        Near = Built.Count == 0 ? -RowStep : Math.Min(-ToStreet, Blocks.Count == 0 ? 0 : Blocks.Min(b => b.V) - ToStreet) - Street;
        Rear = Math.Max(Blocks.Count == 0 ? 0 : Blocks.Max(b => b.V), temples.Count > 0 ? RowStep : 0) + 40;
        LayRoads(sea);
    }

    /// <summary>A point of the grid on the bent ground.</summary>
    public (double X, double Z) Bent(double u, double v) =>
        (u + 27 * Math.Sin(v / 170 + _a) + 9 * Math.Sin(v / 71 + _b), v + 25 * Math.Sin(u / 215 + _b + v / 900) + 8 * Math.Sin(u / 83 + _a));

    private void Stand(Item item, double u, double v)
    {
        var (x, z) = Bent(u, v);
        // The middle of what is seen of it stands in the middle of its plot.
        Built.Add(new(item, x - (item.Model.Left + item.Model.Right) / 2, z));
    }

    private void Fill(Block block, List<Tenant> waiting, int most, Vary vary)
    {
        const double gap = 14;
        var room = block.To - block.From;
        var taken = new List<Tenant>();
        double used = 0;
        while (waiting.Count > 0 && taken.Count < most)
        {
            var next = waiting.Take(9).ToList().FindIndex(t => used + t.Draw(t.Variant).Width + (taken.Count > 0 ? gap : 0) <= room);
            if (next < 0) break;
            used += waiting[next].Draw(waiting[next].Variant).Width + (taken.Count > 0 ? gap : 0);
            taken.Add(waiting[next]);
            waiting.RemoveAt(next);
            // Here and there a plot stays a garden.
            if (vary.Next() < 0.13) used += 40;
        }
        if (taken.Count == 0) return;
        Blocks.Add(block);
        _used.Add((block.Row, block.Column));
        // A house in the left half turns to the avenue on its left, one in the right half to that on its right.
        var items = taken.Select((t, i) => t.Draw(t.Variant - t.Variant % 2 + (i * 2 < taken.Count - 1 || (i * 2 == taken.Count - 1 && t.Variant % 2 == 0) ? 0 : 1))).ToList();
        var between = Math.Min(30, (room - items.Sum(i => i.Width)) / Math.Max(1, items.Count - 1 + 0.6));
        var spare = room - items.Sum(i => i.Width) - between * (items.Count - 1);
        var u = block.From + Math.Max(0, spare) * (0.3 + 0.4 * vary.Next());
        foreach (var item in items)
        {
            // A large house stands farther back from the street, for its yard reaches farther.
            Stand(item, u + item.Width / 2 + (vary.Next() - 0.5) * Math.Min(8, Math.Max(0, between)), block.V + (item.Width - 58) * 0.2 + (vary.Next() - 0.5) * 12);
            u += item.Width + between;
        }
    }

    private void LayRoads(bool sea)
    {
        var rows = Blocks.GroupBy(b => b.Row).ToDictionary(g => g.Key, g => (From: Math.Min(-Square, g.Min(b => b.From) - 6), To: Math.Max(Square, g.Max(b => b.To) + 6)));
        if (!rows.ContainsKey(1)) rows[1] = (-Square, Square);
        if (!rows.ContainsKey(0)) rows[0] = (-Square, Square);
        int first = rows.Keys.Min(), last = rows.Keys.Max();
        // The streets: each before its row. A row that is skipped between two others has its street too.
        for (var row = first; row <= last; row++)
        {
            if (!rows.TryGetValue(row, out var reach)) rows[row] = reach = (-Square, Square);
            var v = row * RowStep - ToStreet;
            Roads.Add(new(Street, false, Line(reach.From - Street / 2, reach.To + Street / 2, u => Bent(u, v))));
        }
        // The avenues: each from the first to the last row with houses beside it.
        for (var side = -1; side <= 1; side += 2)
            for (var k = 0; ; k++)
            {
                var u = side * (Square + k * BlockStep);
                var beside = Enumerable.Range(first, last - first + 1).Where(r => side < 0 ? rows[r].From < u + BlockStep / 2 : rows[r].To > u - BlockStep / 2).ToList();
                // An avenue has blocks on both sides: the outer edge of the settlement has none.
                if (beside.Count == 0 || (k > 0 && !_used.Any(b => b.Column == side * (k + 1)))) break;
                if (beside.Count > 1) Roads.Add(new(Avenue * 0.85, false, Line(beside[0] * RowStep - ToStreet - Street / 2, beside[^1] * RowStep - ToStreet + Street / 2, v => Bent(u, v))));
            }
        // The main road comes from the viewer to the square.
        Roads.Add(new(Avenue * 1.15, true, Line(first * RowStep - ToStreet, -ToStreet + 6, v => Bent(0, v))));
        Exits = (first * RowStep - ToStreet, last * RowStep - ToStreet, rows[1].From, rows[1].To);
        First = sea ? null : first;
    }

    /// <summary>Where the roads leave the settlement: its front and its rear street, and the two ends of the street behind the square.</summary>
    public (double Front, double Rear, double Left, double Right) Exits { get; private set; }

    /// <summary>The nearest row, or null for a settlement by the sea, whose main road ends at the water.</summary>
    public int? First { get; private set; }

    public static IReadOnlyList<(double X, double Z)> Line(double from, double to, Func<double, (double, double)> at)
    {
        var length = Math.Abs(to - from);
        var n = Math.Max(2, (int)(length / 16));
        // Closer points at both ends, where a road is rounded off.
        double[] ends = length > 40 ? [1, 3, 6] : [];
        return [.. Enumerable.Range(0, n + 1).Select(i => length * i / n).Concat(ends).Concat(ends.Select(e => length - e)).Order().Select(l => at(from + (to - from) * l / Math.Max(1e-6, length)))];
    }

    /// <summary>Whether a point of the ground is in the settlement, or as near to a building as given.</summary>
    public bool Holds(double x, double z, double around) =>
        (Math.Abs(x) < Square + around && z > -ToStreet - around && z < RowStep + around)
        || Built.Any(b => Math.Abs(x - b.X) < b.Item.Width / 2 + around && z > b.Z - ToStreet - around && z < b.Z + 40 + around);

    /// <summary>Whether a point of the ground is on a road or at its edge.</summary>
    public bool OnRoad(double x, double z, double around) =>
        Roads.Any(r => r.Way.Any(p => Math.Abs(p.X - x) < r.Width / 2 + around + 8 && Math.Abs(p.Z - z) < r.Width / 2 + around + 8));
}
