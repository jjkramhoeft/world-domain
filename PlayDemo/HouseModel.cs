using System.Globalization;
using System.Text;

namespace PlayDemo;

/// <summary>A point or a direction of a <see cref="HouseModel"/>: x along the front, y away from the front, z up.</summary>
internal readonly record struct P3(double X, double Y, double Z)
{
    public static P3 operator +(P3 a, P3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static P3 operator -(P3 a, P3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static P3 operator *(P3 a, double k) => new(a.X * k, a.Y * k, a.Z * k);
    public P3 Cross(P3 b) => new(Y * b.Z - Z * b.Y, Z * b.X - X * b.Z, X * b.Y - Y * b.X);
    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);
    public P3 Unit => Length < 1e-9 ? this : this * (1 / Length);
}

/// <summary>A box on the ground or on another: its near left corner, and its width, depth and height.</summary>
internal readonly record struct Block(double X, double Y, double Z, double W, double D, double H)
{
    public static Block Centred(double w, double d, double h, double z = 0) => new(-w / 2, -d / 2, z, w, d, h);
    public double Top => Z + H;
    public double MidX => X + W / 2;
    public double MidY => Y + D / 2;
    public Block Grow(double by) => new(X - by, Y - by, Z, W + 2 * by, D + 2 * by, H);
}

/// <summary>
/// A flat side of a model. What is drawn on it is given in its own two numbers, u along it and v up
/// it, and is cut off at its outline (<see cref="Shape"/>, convex and counterclockwise).
/// </summary>
internal sealed record Face(P3 O, P3 U, P3 V, (double U, double V)[] Shape, double Light, bool Seen)
{
    public double W => Shape.Max(p => p.U);
    public double H => Shape.Max(p => p.V);
}

/// <summary>What a wall or a roof is made of: how its surface is drawn.</summary>
internal enum Stuff { Plain, Plaster, Brick, Stone, Planks, Boards, Tile, Shingle, Thatch, Turf, Hide }

/// <summary>The top of a door or a window.</summary>
internal enum Head { Flat, Round, Pointed }

/// <summary>The doors and the windows of a house: their size, their head and their colors. <c>Lit</c> is the share of the windows with a light in them.</summary>
internal sealed record Openings(double W, double H, Head Head, string Frame, string Door, string? Shutter = null, double Lit = 0.35, double Sill = 4.5, double Pitch = 11);

/// <summary>
/// A building made of solid parts and drawn as SVG (docs/plans/skyline-and-way-rose.md, "How a house is
/// drawn"). It is seen from a little above and from a corner, turned by its yaw. The sun stands to the
/// left of the viewer, for every model: a side in the light is warmer and one in the shade cooler, so no
/// part has an outline. A side that looks away is left out, and the parts are drawn the farthest first.
/// </summary>
internal sealed class HouseModel
{
    private const double SinPitch = 0.375, CosPitch = 0.927;
    private static readonly P3 Sun = new P3(-0.60, -0.42, 0.68).Unit;
    public const string Glass = "#2f4356", Glow = "#ffc65c", Gold = "#e8b13c", Wood = "#6e4f34", DarkWood = "#4a3526", Iron = "#4b5057", Leaf = "#5f8a45";

    private readonly double _cos, _sin;
    private readonly Vary _vary;
    private readonly List<(double Depth, HousePen Pen)> _parts = [];
    private readonly HousePen _ground = new();
    private HousePen _pen;

    public HouseModel(double yaw, int seed)
    {
        (_sin, _cos) = Math.SinCos(yaw * Math.PI / 180);
        _vary = new Vary(seed, 17);
        _pen = _ground;
    }

    /// <summary>Whether the things in the yard stand at the other end of the house than they are written.</summary>
    public bool Swapped { get; init; }

    private double Put(double x) => Swapped ? -x : x;

    /// <summary>How far the drawing reaches from the middle of the model on the ground: to the left, to the right and up.</summary>
    public double Left { get; private set; }
    public double Right { get; private set; }
    public double Top { get; private set; }

    /// <summary>Where the smoke of the house leaves it, on the picture.</summary>
    public (double X, double Y) Vent { get; private set; }

    public double Next() => _vary.Next();
    public double Between(double a, double b) => a + (b - a) * _vary.Next();
    public T Pick<T>(params T[] of) => of[(int)(_vary.Next() * of.Length)];

    /// <summary>Starts a part that stands at a point of the ground. The nearer part is drawn later; the bias brings one nearer that lies on another.</summary>
    public HouseModel At(double x, double y, double bias = 0)
    {
        _parts.Add((y * _cos - x * _sin - bias, _pen = new HousePen()));
        return this;
    }

    public void VentAt(P3 p) => Vent = On(p);

    public override string ToString() => _ground + string.Concat(_parts.OrderByDescending(p => p.Depth).Select(p => p.Pen.ToString()));

    // ───────────────────────── The view and the light ─────────────────────────

    private (double X, double Y) On(P3 p) => (p.X * _cos + p.Y * _sin, -(p.Z * CosPitch + (p.Y * _cos - p.X * _sin) * SinPitch));

    private (double X, double Y) Seen(P3 p)
    {
        var at = On(p);
        Left = Math.Min(Left, at.X);
        Right = Math.Max(Right, at.X);
        Top = Math.Min(Top, at.Y);
        return at;
    }

    private (double Light, bool Seen) Facing(P3 normal)
    {
        var n = normal.Unit;
        double right = n.X * _cos + n.Y * _sin, away = n.Y * _cos - n.X * _sin;
        return (right * Sun.X + away * Sun.Y + n.Z * Sun.Z, -away * CosPitch + n.Z * SinPitch > 0.004);
    }

    /// <summary>A color in the light: warmer where the sun falls on it, cooler and darker in the shade. Light is from −1 to 1.</summary>
    public static string Tone(string hex, double light)
    {
        light = Math.Round(Math.Clamp(light, -1, 1) * 14) / 14;
        int r = Convert.ToInt32(hex.Substring(1, 2), 16), g = Convert.ToInt32(hex.Substring(3, 2), 16), b = Convert.ToInt32(hex.Substring(5, 2), 16);
        var ((tr, tg, tb), by) = light > 0.4 ? ((255, 232, 182), (light - 0.4) * 0.42) : ((34, 36, 78), (0.4 - light) * 0.5);
        int Mix(int from, int to) => (int)Math.Round(from + (to - from) * by);
        return $"#{Mix(r, tr):x2}{Mix(g, tg):x2}{Mix(b, tb):x2}";
    }

    // ───────────────────────── Faces ─────────────────────────

    public Face FaceOf(P3 o, P3 u, P3 v, params (double U, double V)[] shape)
    {
        var (light, seen) = Facing(u.Cross(v));
        return new Face(o, u.Unit, v.Unit, shape, light, seen);
    }

    private static (double, double)[] Rect(double w, double h) => [(0, 0), (w, 0), (w, h), (0, h)];

    /// <summary>The front of a box, with a gable of this height on it.</summary>
    public Face Front(Block b, double gable = 0) => FaceOf(new(b.X, b.Y, b.Z), new(1, 0, 0), new(0, 0, 1), Gabled(b.W, b.H, gable));

    /// <summary>The side of a box that can be seen: the right one, or the left one where the model is turned the other way.</summary>
    public Face Side(Block b, double gable = 0) => _sin >= 0
        ? FaceOf(new(b.X + b.W, b.Y, b.Z), new(0, 1, 0), new(0, 0, 1), Gabled(b.D, b.H, gable))
        : FaceOf(new(b.X, b.Y + b.D, b.Z), new(0, -1, 0), new(0, 0, 1), Gabled(b.D, b.H, gable));

    public Face Lid(Block b) => FaceOf(new(b.X, b.Y, b.Top), new(1, 0, 0), new(0, 1, 0), Rect(b.W, b.D));

    private static (double, double)[] Gabled(double w, double h, double gable) =>
        gable <= 0 ? Rect(w, h) : [(0, 0), (w, 0), (w, h), (w / 2, h + gable), (0, h)];

    /// <summary>A flat piece at the side of a round wall: its middle is at the angle (−90 is the front), its foot at the height z.</summary>
    public Face Tangent(double x, double y, double r, double degrees, double z, double w, double h)
    {
        var (s, c) = Math.SinCos(degrees * Math.PI / 180);
        P3 u = new(-s, c, 0);
        return FaceOf(new P3(x + c * r, y + s * r, z) - u * (w / 2), u, new(0, 0, 1), Rect(w, h));
    }

    /// <summary>1 where the right side is seen beside the front, −1 where the left one is.</summary>
    public int Turn => _sin >= 0 ? 1 : -1;

    /// <summary>The angle of a round wall that looks at the viewer, turned by some degrees to the right.</summary>
    public double Toward(double degrees) => -90 + Math.Atan2(_sin, _cos) * 180 / Math.PI + degrees;

    // ───────────────────────── Drawing on a face ─────────────────────────

    /// <summary>Fills a piece of a face. The light is that of the face with something added: below 0 darker, above lighter.</summary>
    public void Fill(Face f, string color, double add = 0, params (double U, double V)[] shape)
    {
        if (!f.Seen) return;
        var cut = shape.Length == 0 ? f.Shape : Cut(shape, f.Shape);
        if (cut.Length > 2) _pen.Shape(cut.Select(p => Seen(f.O + f.U * p.Item1 + f.V * p.Item2)), Tone(color, f.Light + add));
    }

    public void Box(Face f, double u, double v, double w, double h, string color, double add = 0) =>
        Fill(f, color, add, (u, v), (u + w, v), (u + w, v + h), (u, v + h));

    /// <summary>A color that gives light itself: neither the sun nor the shade changes it.</summary>
    private void Shine(Face f, string color, (double, double)[] shape)
    {
        if (f.Seen && Cut(shape, f.Shape) is { Length: > 2 } cut) _pen.Shape(cut.Select(p => Seen(f.O + f.U * p.Item1 + f.V * p.Item2)), color);
    }

    public void Line(Face f, double u0, double v0, double u1, double v1, string color, double width, double add = 0)
    {
        if (!f.Seen || !Cut(ref u0, ref v0, ref u1, ref v1, f.Shape)) return;
        _pen.Line([Seen(f.O + f.U * u0 + f.V * v0), Seen(f.O + f.U * u1 + f.V * v1)], Tone(color, f.Light + add), width);
    }

    /// <summary>A beam that lies on a face.</summary>
    public void Beam(Face f, double u0, double v0, double u1, double v1, double width, string color, double add = 0)
    {
        double l = Math.Sqrt((u1 - u0) * (u1 - u0) + (v1 - v0) * (v1 - v0)), a = (u1 - u0) / l * width / 2, b = (v1 - v0) / l * width / 2;
        Fill(f, color, add, (u0 + b, v0 - a), (u1 + b, v1 - a), (u1 - b, v1 + a), (u0 - b, v0 + a));
    }

    private static (double U, double V)[] Cut((double U, double V)[] shape, (double U, double V)[] by)
    {
        var left = shape.ToList();
        for (var i = 0; i < by.Length && left.Count > 0; i++)
        {
            var (a, b) = (by[i], by[(i + 1) % by.Length]);
            double In((double U, double V) p) => (b.U - a.U) * (p.V - a.V) - (b.V - a.V) * (p.U - a.U);
            var next = new List<(double, double)>();
            for (var k = 0; k < left.Count; k++)
            {
                var (p, q) = (left[k], left[(k + 1) % left.Count]);
                double ip = In(p), iq = In(q);
                if (ip >= 0) next.Add(p);
                if (ip >= 0 != iq >= 0) next.Add((p.U + (q.U - p.U) * ip / (ip - iq), p.V + (q.V - p.V) * ip / (ip - iq)));
            }
            left = next;
        }
        return [.. left];
    }

    private static bool Cut(ref double u0, ref double v0, ref double u1, ref double v1, (double U, double V)[] by)
    {
        double from = 0, to = 1, du = u1 - u0, dv = v1 - v0;
        for (var i = 0; i < by.Length; i++)
        {
            var (a, b) = (by[i], by[(i + 1) % by.Length]);
            double at = (b.U - a.U) * (v0 - a.V) - (b.V - a.V) * (u0 - a.U), by1 = (b.U - a.U) * dv - (b.V - a.V) * du;
            if (Math.Abs(by1) < 1e-9) { if (at < 0) return false; continue; }
            var t = -at / by1;
            if (by1 > 0) from = Math.Max(from, t); else to = Math.Min(to, t);
        }
        if (to - from < 1e-3) return false;
        (u1, v1) = (u0 + du * to, v0 + dv * to);
        (u0, v0) = (u0 + du * from, v0 + dv * from);
        return true;
    }

    // ───────────────────────── What a surface is made of ─────────────────────────

    /// <summary>Covers a face with a material: its color, the pieces that are lighter or darker than the rest, and its joints.</summary>
    public void Cover(Face f, Stuff stuff, string color)
    {
        if (!f.Seen) return;
        Fill(f, color);
        double w = f.W, h = f.H;
        switch (stuff)
        {
            case Stuff.Plaster:
                for (var i = 0; i < 3; i++) Box(f, Next() * w, Next() * h, Between(4, 9), Between(2, 4), color, Next() < 0.5 ? 0.16 : -0.14);
                Box(f, 0, 0, w, 1.6, "#7d6c55", -0.05);
                break;
            case Stuff.Brick: Courses(f, color, 2.1, 4.4, 0.16, 0.3, 0.3); break;
            case Stuff.Stone: Courses(f, color, 3.6, 6.4, 0.34, 0.34, 0.45); break;
            case Stuff.Tile: Courses(f, color, 2.5, 2.8, 0.2, 0.26, 0.5, true); break;
            case Stuff.Shingle: Courses(f, color, 3.4, 3.2, 0.3, 0.3, 0.5); break;
            case Stuff.Planks:
                for (var v = 0.0; v < h; v += 2.8) if (Next() < 0.4) Box(f, Next() * w * 0.5, v, w * Between(0.3, 0.6), 2.8, color, Between(-0.16, 0.16));
                for (var v = 0.0; v < h; v += 2.8) Line(f, 0, v, w, v, color, 0.55, -0.42);
                break;
            case Stuff.Boards:
                for (var u = 0.0; u < w; u += 3) if (Next() < 0.45) Box(f, u, 0, 3, h, color, Between(-0.18, 0.18));
                for (var u = 0.0; u < w; u += 3) Line(f, u, 0, u, h, color, 0.5, -0.4);
                break;
            case Stuff.Thatch:
                for (var v = 0.22; v < 1; v += 0.26) Box(f, 0, v * h, w, h * 0.05, color, -0.2);
                Strokes(f, color, 0.13, 4.5, 0.55);
                Box(f, 0, 0, w, 1.5, color, -0.34);
                break;
            case Stuff.Turf:
                for (var i = 0; i < 6; i++) Box(f, Next() * w, Next() * h, Between(5, 12), Between(2, 4), color, Between(-0.2, 0.2));
                Strokes(f, color, 0.1, 2.2, 0.6);
                for (var i = 0; i < w * h / 90; i++) { double u = Next() * w, v = Next() * h; Box(f, u, v, 0.9, 0.9, Pick("#f3e9a8", "#ffffff", "#e2a7b8"), 0.3); }
                break;
            case Stuff.Hide:
                for (var i = 0; i < 4; i++) Box(f, Next() * w, Next() * h, Between(5, 9), Between(4, 8), color, Between(-0.22, 0.2));
                break;
        }
    }

    /// <summary>Rows of bricks, stones or tiles: the joints between the rows, those between the pieces, and some pieces of another tone.</summary>
    private void Courses(Face f, string color, double row, double piece, double share, double spread, double width, bool tiles = false)
    {
        double w = f.W, h = f.H;
        var n = 0;
        // Four tones, one after the other: pieces of one tone are one element of the drawing.
        var pieces = new List<(double U, double V)>[4];
        for (var i = 0; i < 4; i++) pieces[i] = [];
        for (var v = 0.0; v < h; v += row, n++)
            for (var u = n % 2 * piece * -0.5; u < w; u += piece)
                if (Next() < share) pieces[(int)(Next() * 4)].Add((u, v));
        for (var i = 0; i < 4; i++) foreach (var (u, v) in pieces[i]) Box(f, u, v, piece, row, color, (i - 1.5) / 1.5 * spread * 0.85);
        n = 0;
        for (var v = 0.0; v < h; v += row)
            Line(f, 0, v, w, v, color, width, -0.4);
        n = 0;
        if (!tiles) for (var v = 0.0; v < h; v += row, n++) for (var u = n % 2 * piece * 0.5; u < w; u += piece) Line(f, u, v, u, v + row, color, width * 0.8, -0.3);
        if (tiles) for (var u = piece; u < w; u += piece) Line(f, u, 0, u, h, color, width * 0.55, -0.22);
    }

    /// <summary>Short strokes down a face: straw, reed or grass.</summary>
    private void Strokes(Face f, string color, double density, double length, double width)
    {
        double w = f.W, h = f.H;
        foreach (var add in (double[])[-0.34, 0.34])
            for (var i = 0; i < w * h * density / 2; i++)
            {
                double u = Next() * w, v = Next() * h;
                Line(f, u, v, u + Between(-0.5, 0.5), v + length * Between(0.6, 1.2), color, width, add);
            }
    }

    /// <summary>The timber frame of a wall: posts, rails and braces, with a king post in a gable.</summary>
    public void Timber(Face f, string color, double floor, double width = 1.5)
    {
        double w = f.W, wall = f.Shape.Length == 5 ? f.Shape[2].V : f.H;
        var bays = Math.Max(2, (int)Math.Round(w / 10));
        for (var i = 0; i <= bays; i++)
        {
            var u = Math.Clamp(i * w / bays, width / 2, w - width / 2);
            Beam(f, u, 0, u, wall, width, color);
        }
        for (var v = 0.0; v < wall + 1; v += floor)
        {
            Beam(f, 0, Math.Min(v + width / 2, wall), w, Math.Min(v + width / 2, wall), width, color);
            if (v + floor > wall + 1) continue;
            Beam(f, 0, v, w / bays, v + floor, width * 0.8, color);
            Beam(f, w, v, w - w / bays, v + floor, width * 0.8, color);
        }
        if (f.Shape.Length != 5) return;
        var top = f.H - wall;
        Beam(f, 0, wall, w, wall, width, color);
        Beam(f, w / 2, wall, w / 2, f.H, width, color);
        Beam(f, w * 0.22, wall + top * 0.42, w * 0.78, wall + top * 0.42, width, color);
        Beam(f, w * 0.28, wall, w * 0.5, wall + top * 0.42, width * 0.8, color);
        Beam(f, w * 0.72, wall, w * 0.5, wall + top * 0.42, width * 0.8, color);
    }

    // ───────────────────────── Doors and windows ─────────────────────────

    private static (double, double)[] Opening(double u, double v, double w, double h, Head head)
    {
        if (head == Head.Flat) return [(u - w / 2, v), (u + w / 2, v), (u + w / 2, v + h), (u - w / 2, v + h)];
        var shape = new List<(double, double)> { (u - w / 2, v), (u + w / 2, v) };
        var spring = v + Math.Max(h * 0.3, h - w * (head == Head.Round ? 0.5 : 0.95));
        for (var i = 0; i <= 8; i++)
        {
            var t = i / 8.0;
            shape.Add(head == Head.Round
                ? (u + w / 2 * Math.Cos(t * Math.PI), spring + (v + h - spring) * Math.Sin(t * Math.PI))
                : (u + w / 2 * (1 - 2 * t), spring + (v + h - spring) * Math.Pow(1 - Math.Abs(1 - 2 * t), 0.62)));
        }
        return [.. shape];
    }

    public void Window(Face f, double u, double v, double w, double h, Head head, string frame, string? shutter = null, bool lit = false)
    {
        if (!f.Seen) return;
        if (shutter is not null)
            foreach (var at in (double[])[u - w * 1.02 - 0.5, u + w * 0.52 + 0.5])
            {
                Box(f, at, v - 0.3, w * 0.5, h + 0.6, shutter);
                for (var y = v + 1; y < v + h; y += 1.6) Line(f, at, y, at + w * 0.5, y, shutter, 0.4, -0.4);
            }
        Fill(f, frame, 0.12, Opening(u, v - 0.8, w + 1.6, h + 1.6, head));
        if (lit) Shine(f, Glow, Opening(u, v, w, h, head)); else Fill(f, Glass, -0.1, Opening(u, v, w, h, head));
        // The light in the glass, or the shade the wall throws into the opening.
        if (lit) Shine(f, "#fff0b8", Opening(u, v, w * 0.6, h * 0.55, head));
        else Fill(f, "#8fb0bf", 0.2, (u - w * 0.5, v + h * 0.35), (u + w * 0.05, v + h * 0.95), (u - w * 0.5, v + h * 0.95));
        Line(f, u, v, u, v + h, frame, 0.6, -0.1);
        if (h > 4) Line(f, u - w / 2, v + h * 0.52, u + w / 2, v + h * 0.52, frame, 0.6, -0.1);
        Box(f, u - w / 2 - 1.2, v - 1.5, w + 2.4, 0.9, frame, 0.3);
        Box(f, u - w / 2 - 0.8, v - 2.3, w + 1.6, 0.8, frame, -0.55);
    }

    public void Door(Face f, double u, double w, double h, Head head, string color, string frame, double v = 0)
    {
        if (!f.Seen) return;
        Fill(f, frame, 0.05, Opening(u, v, w + 2.4, h + 1.2, head));
        Fill(f, color, 0, Opening(u, v, w, h, head));
        Fill(f, color, -0.45, (u - w / 2, v), (u - w / 2 + 0.9, v), (u - w / 2 + 0.9, v + h * 0.8), (u - w / 2, v + h * 0.8));
        for (var i = 1; i < 4; i++) Line(f, u - w / 2 + i * w / 4, v, u - w / 2 + i * w / 4, v + h * 0.86, color, 0.4, -0.45);
        Line(f, u - w / 2 + 0.4, v + h * 0.26, u + w / 2 - 0.4, v + h * 0.26, Iron, 0.7);
        Line(f, u - w / 2 + 0.4, v + h * 0.66, u + w / 2 - 0.4, v + h * 0.66, Iron, 0.7);
        Box(f, u + w * 0.2, v + h * 0.42, 0.9, 0.9, Gold, 0.4);
        Box(f, u - w / 2 - 1.6, v, w + 3.2, 0.9, "#b7ab96", 0.2);
    }

    /// <summary>The windows of a wall, in rows of one floor each, with the door in the middle of the lowest.</summary>
    public void Facade(Face f, Openings o, int floors, double floor, bool door)
    {
        var n = Math.Clamp((int)Math.Round(f.W / o.Pitch), 1, 5);
        for (var k = 0; k < floors; k++)
            for (var i = 0; i < n; i++)
            {
                var u = (i + 0.5) * f.W / n;
                if (door && k == 0 && i == n / 2) Door(f, u, 5.2, 8.6, o.Head, o.Door, o.Frame);
                else Window(f, u, k * floor + o.Sill, o.W, o.H, o.Head, o.Frame, o.Shutter, Next() < o.Lit);
            }
    }

    // ───────────────────────── Bodies ─────────────────────────

    /// <summary>The walls of a box, and its top. The two sides that can be seen come back, to draw on.</summary>
    public (Face Front, Face Side) Walls(Block b, Stuff stuff, string color, bool lid = false)
    {
        Shade(b);
        var (front, side) = (Front(b), Side(b));
        Cover(front, stuff, color);
        Cover(side, stuff, color);
        if (lid) Fill(Lid(b), color, -0.04);
        return (front, side);
    }

    /// <summary>
    /// A house under a roof with two slopes. The gable is at the front, or else at the side. The roof
    /// reaches over the walls, and its boards have a color of their own.
    /// </summary>
    public (Face Front, Face Side) Gabled(Block b, bool atFront, double rise, double over, Stuff roof, string roofColor, Stuff wall, string wallColor, string boards, double thick = 1.6)
    {
        Shade(b with { H = b.H + rise * 0.6 });
        var (front, side) = (Front(b, atFront ? rise : 0), Side(b, atFront ? 0 : rise));
        Cover(front, wall, wallColor);
        Cover(side, wall, wallColor);
        // The shade under the eaves.
        var low = atFront ? side : front;
        Box(low, 0, b.H - over * 0.9 - 1.5, low.W, over + 2, wallColor, -0.5);

        double half = (atFront ? b.W : b.D) / 2, slope = rise / half, reach = half + over, eaves = b.Top - over * slope, ridge = b.Top + rise + 0.6;
        double length = Math.Sqrt(reach * reach + (ridge - eaves) * (ridge - eaves)), along = (atFront ? b.D : b.W) + 2 * over;
        (double, double)[] sheet = Rect(along, length);
        Face[] slopes = atFront
            ? [FaceOf(new(b.MidX - reach, b.Y + b.D + over, eaves), new(0, -1, 0), new(reach, 0, ridge - eaves), sheet),
               FaceOf(new(b.MidX + reach, b.Y - over, eaves), new(0, 1, 0), new(-reach, 0, ridge - eaves), sheet)]
            : [FaceOf(new(b.X - over, b.MidY - reach, eaves), new(1, 0, 0), new(0, reach, ridge - eaves), sheet)];
        foreach (var f in slopes)
        {
            if (!f.Seen) continue;
            // The board at the foot of the slope, under what covers it.
            Fill(f with { O = f.O - new P3(0, 0, thick), V = new(0, 0, 1), Shape = Rect(along, thick) }, boards, -0.35);
            Cover(f, roof, roofColor);
            Box(f, 0, length - 1.7, along, 1.7, roofColor, 0.22);
            Box(f, 0, length - 2.3, along, 0.6, roofColor, -0.4);
        }

        // The boards along the gable that is seen.
        var end = atFront
            ? FaceOf(new(b.MidX - reach, b.Y - over, eaves - thick), new(1, 0, 0), new(0, 0, 1))
            : _sin >= 0 ? FaceOf(new(b.X + b.W + over, b.MidY - reach, eaves - thick), new(0, 1, 0), new(0, 0, 1))
            : FaceOf(new(b.X - over, b.MidY + reach, eaves - thick), new(0, -1, 0), new(0, 0, 1));
        var high = ridge - eaves;
        foreach (var (u, sign) in ((double, double)[])[(0, 1), (2 * reach, -1)])
        {
            (double, double)[] board = [(u, 0), (u + sign * reach, high), (u + sign * reach, high + thick), (u, thick)];
            var laid = sign > 0 ? board : board.Reverse().ToArray();
            Fill(end with { Shape = laid }, boards, 0.1);
        }
        return (front, side);
    }

    /// <summary>
    /// A roof with four slopes over a box, in rings from the eaves up: each ring is so far in from
    /// the walls (below 0 past them) and so high over them. Rings that rise faster and faster make a
    /// roof that swings up.
    /// </summary>
    public void Hipped(Block b, Stuff stuff, string color, string boards, params (double In, double Up)[] rings)
    {
        P3 Corner((double In, double Up) r, int k)
        {
            double ix = Math.Min(r.In, b.W / 2), iy = Math.Min(r.In, b.D / 2), z = b.Top + r.Up;
            return k switch
            {
                0 => new(b.X + ix, b.Y + iy, z),
                1 => new(b.X + b.W - ix, b.Y + iy, z),
                2 => new(b.X + b.W - ix, b.Y + b.D - iy, z),
                _ => new(b.X + ix, b.Y + b.D - iy, z),
            };
        }
        for (var i = 0; i + 1 < rings.Length; i++)
            for (var k = 3; k >= 0; k--)
            {
                P3 a = Corner(rings[i], k), c = Corner(rings[i], (k + 1) % 4), d = Corner(rings[i + 1], (k + 1) % 4), e = Corner(rings[i + 1], k);
                P3 u = (c - a).Unit, up = (e + d) * 0.5 - (a + c) * 0.5;
                double wide = (c - a).Length, high = up.Length, topWide = (d - e).Length, inset = (wide - topWide) / 2;
                var f = topWide < 0.2 ? FaceOf(a, u, up, (0, 0), (wide, 0), (wide / 2, high)) : FaceOf(a, u, up, (0, 0), (wide, 0), (wide - inset, high), (inset, high));
                if (!f.Seen) continue;
                if (i == 0) Fill(f with { O = a - new P3(0, 0, 1.5), V = new(0, 0, 1), Shape = Rect(wide, 1.5) }, boards, -0.3);
                Cover(f, stuff, color);
                Beam(f, 0, 0, topWide < 0.2 ? wide / 2 : inset, high, 1.1, color, 0.2);
                if (i == rings.Length - 2 && topWide > 0.2) Box(f, 0, high - 1.4, wide, 1.4, color, 0.25);
            }
    }

    /// <summary>
    /// A round body: its outline from the foot up, as a distance from its axis and a height. The
    /// squash makes it longer along the front than it is deep.
    /// </summary>
    public void Round(double x, double y, string color, (double R, double Z)[] outline, int sides = 24, double squash = 1, bool shade = true)
    {
        if (shade)
        {
            var (r, z) = (outline.Max(p => p.R), outline.Max(p => p.Z));
            Shade(new(x - r * 0.8, y - r * squash * 0.8, 0, r * 1.6, r * squash * 1.6, z * 0.7));
        }
        var tones = new Dictionary<string, List<(double, double)[]>>();
        P3 Point((double R, double Z) p, int k)
        {
            var (s, c) = Math.SinCos(k * 2 * Math.PI / sides);
            return new(x + c * p.R, y + s * p.R * squash, p.Z);
        }
        for (var i = 0; i + 1 < outline.Length; i++)
            for (var k = 0; k < sides; k++)
            {
                P3 a = Point(outline[i], k), b = Point(outline[i], k + 1), c = Point(outline[i + 1], k + 1), d = Point(outline[i + 1], k);
                var n = (b - a).Length > 1e-6 ? (b - a).Cross(d - a + (c - b)) : (c - d).Cross(d - a);
                var (light, seen) = Facing(n);
                if (!seen) continue;
                var tone = Tone(color, light);
                if (!tones.TryGetValue(tone, out var list)) tones[tone] = list = [];
                list.Add([Seen(a), Seen(b), Seen(c), Seen(d)]);
            }
        foreach (var (tone, shapes) in tones)
            foreach (var shape in shapes) _pen.Shape(shape, tone);
    }

    /// <summary>Strokes down a round body between two rings of its outline: straw, seams or poles.</summary>
    public void Strands(double x, double y, (double R, double Z) low, (double R, double Z) high, int count, string color, double width, double squash = 1, bool even = false)
    {
        var strokes = new List<(string Tone, (double, double)[] Points)>();
        for (var i = 0; i < count; i++)
        {
            var angle = (Toward(even ? -84 + 168.0 * i / Math.Max(1, count - 1) : Between(-88, 88))) * Math.PI / 180;
            double t0 = even ? 0 : Next() * 0.8, t1 = even ? 1 : t0 + Between(0.12, 0.3);
            P3 On(double t) => new(x + Math.Cos(angle) * (low.R + (high.R - low.R) * t), y + Math.Sin(angle) * (low.R + (high.R - low.R) * t) * squash, low.Z + (high.Z - low.Z) * t);
            var (light, _) = Facing(new(Math.Cos(angle), Math.Sin(angle), 0.6));
            // Rounded, so that many strokes share a tone and with it an element.
            strokes.Add((Tone(color, Math.Round((light + (even ? 0 : i % 2 == 0 ? 0.3 : -0.35)) * 4) / 4), [Seen(On(t0)), Seen(On(Math.Min(1, t1)))]));
        }
        foreach (var tone in strokes.GroupBy(s => s.Tone)) foreach (var stroke in tone) _pen.Line(stroke.Points, tone.Key, width);
    }

    /// <summary>A ring around a round body, as far as it can be seen.</summary>
    public void Ring(double x, double y, double r, double z, string color, double width, double squash = 1, double from = -90, double to = 90)
    {
        var points = Enumerable.Range(0, 13).Select(i => Toward(from + (to - from) * i / 12) * Math.PI / 180)
            .Select(a => Seen(new P3(x + Math.Cos(a) * r, y + Math.Sin(a) * r * squash, z)));
        _pen.Line([.. points], Tone(color, 0.35), width);
    }

    /// <summary>A pole, a rope or a rail through points in space.</summary>
    public void Pole(string color, double width, params P3[] points)
    {
        _pen.Line([.. points.Select(Seen)], Tone(color, 0.1), width);
        if (width >= 1.4) _pen.Line([.. points.Select(p => { var (x, y) = Seen(p); return (x - width * 0.22, y - width * 0.1); })], Tone(color, 0.75), width * 0.35);
    }

    /// <summary>A flat piece of cloth or board in space, seen from both sides.</summary>
    public void Sheet(string color, double add, params P3[] points)
    {
        var (light, seen) = Facing((points[1] - points[0]).Cross(points[2] - points[0]));
        _pen.Shape(points.Select(Seen), Tone(color, (seen ? light : -light) * 0.7 + 0.2 + add));
    }

    /// <summary>Leaves or a cloud of them: balls that share one shade, one middle tone and one light.</summary>
    public void Leaves(string color, params (P3 At, double R)[] balls)
    {
        // A ball is a body with a ragged edge; the light falls on it in tufts, more of them toward the sun.
        foreach (var (light, body, shift, tufts, size, reach) in ((double, double, double, int, double, double)[])
            [(-0.35, 0.86, 0, 9, 0.3, 0.76), (0.1, 0.62, 0.16, 7, 0.27, 0.6), (0.55, 0, 0.26, 8, 0.24, 0.52), (1, 0, 0.4, 5, 0.15, 0.4)])
            foreach (var (at, r) in balls)
            {
                var (x, y) = Seen(at);
                Seen(at + new P3(0, 0, r));
                x -= r * shift * 0.8;
                y -= r * shift;
                var tone = Tone(color, light);
                if (body > 0) _pen.Disc(x, y, r * body, tone);
                // A leaf is not drawn on a bush that is smaller than it.
                if (r < 1.6) { if (body == 0) _pen.Disc(x, y, r * size * 1.4, tone); continue; }
                for (var i = 0; i < tufts; i++)
                {
                    var (s, c) = Math.SinCos((i + Next() * 0.7) * 2 * Math.PI / tufts);
                    var far = body > 0 ? reach : reach * (0.4 + 0.6 * Next());
                    _pen.Disc(x + c * r * far, y + s * r * far, r * size * Between(0.8, 1.15), tone);
                }
            }
    }

    /// <summary>A light: a glow around a bright spot.</summary>
    public void Light(P3 at, double r, string color = Glow)
    {
        var (x, y) = Seen(at);
        _pen.Disc(x, y, r * 2.7, color, 0.12);
        _pen.Disc(x, y, r * 2.1, color, 0.14);
        _pen.Disc(x, y, r * 1.5, color, 0.24);
        _pen.Disc(x, y, r, "#fff3c4");
    }

    // ───────────────────────── The ground ─────────────────────────

    /// <summary>The shadow a box throws on the ground, away from the sun.</summary>
    private void Shade(Block b)
    {
        if (b.Z > 14) return;
        var points = new List<(double X, double Y)>();
        foreach (var (x, y) in ((double, double)[])[(b.X, b.Y), (b.X + b.W, b.Y), (b.X + b.W, b.Y + b.D), (b.X, b.Y + b.D)])
        {
            var (sx, sy) = On(new(x, y, 0));
            points.Add((sx, sy));
            points.Add((sx + b.Top * 0.52, sy - b.Top * 0.36 * SinPitch));
        }
        _ground.Shape(Hull(points), "#1f2440", 0.26);
    }

    private static List<(double X, double Y)> Hull(List<(double X, double Y)> points)
    {
        var sorted = points.OrderBy(p => p.X).ThenBy(p => p.Y).ToList();
        static double Turn((double X, double Y) a, (double X, double Y) b, (double X, double Y) c) => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        List<(double X, double Y)> Half(IEnumerable<(double X, double Y)> of)
        {
            var half = new List<(double X, double Y)>();
            foreach (var p in of)
            {
                while (half.Count > 1 && Turn(half[^2], half[^1], p) <= 0) half.RemoveAt(half.Count - 1);
                half.Add(p);
            }
            half.RemoveAt(half.Count - 1);
            return half;
        }
        return [.. Half(sorted), .. Half(Enumerable.Reverse(sorted))];
    }

    /// <summary>A patch of ground of its own under the house: trodden earth, snow, water or a garden.</summary>
    public void Yard(string color, double rx, double ry, double opacity = 0.55)
    {
        double a = Next() * 6, b = Next() * 6;
        var points = Enumerable.Range(0, 32).Select(i =>
        {
            var t = i * Math.PI / 16;
            var (s, c) = Math.SinCos(t);
            var r = 1 + 0.05 * Math.Sin(3 * t + a) + 0.035 * Math.Sin(5 * t + b);
            return On(new(c * rx * r, s * ry * r, 0));
        });
        _ground.Shape(points, color, opacity);
    }

    // ───────────────────────── Small things ─────────────────────────

    public void Chimney(double x, double y, double from, double to, string color, Stuff stuff = Stuff.Brick, double size = 5)
    {
        var b = new Block(x - size / 2, y - size / 2, from, size, size, to - from);
        Cover(Front(b), stuff, color);
        Cover(Side(b), stuff, color);
        var cap = new Block(x - size / 2 - 0.8, y - size / 2 - 0.8, to, size + 1.6, size + 1.6, 1.4);
        Fill(Front(cap), color, 0.2);
        Fill(Side(cap), color, 0.1);
        Fill(Lid(cap), "#2c2622");
        VentAt(new(x, y, to + 1.5));
    }

    public void Barrel(double x, double y, double size = 1)
    {
        x = Put(x);
        At(x, y).Round(x, y, "#8d6238", [(2 * size, 0), (2.5 * size, 2.5 * size), (2 * size, 5 * size), (0, 5 * size)], 10, 1, false);
        Ring(x, y, 2.3 * size, 1.4 * size, Iron, 0.6);
        Ring(x, y, 2.3 * size, 3.8 * size, Iron, 0.6);
    }

    public void Jar(double x, double y, string color, double size = 1) =>
        At(Put(x), y).Round(Put(x), y, color, [(1.2 * size, 0), (2.4 * size, 2.4 * size), (1.1 * size, 4.6 * size), (1.5 * size, 5.4 * size), (0, 5.2 * size)], 10, 1, false);

    public void Crate(double x, double y, double size = 5)
    {
        x = Put(x);
        At(x, y);
        var (front, side) = Walls(new(x - size / 2, y - size / 2, 0, size, size, size), Stuff.Planks, "#a57c4a", true);
        Beam(front, 0, 0, size, size, 0.9, "#7d5a33");
        Beam(side, 0, 0, size, size, 0.9, "#7d5a33");
    }

    public void Bush(double x, double y, double r, string color, string? flower = null)
    {
        x = Put(x);
        At(x, y).Leaves(color, (new(x - r * 0.6, y, r * 0.7), r * 0.8), (new(x + r * 0.7, y, r * 0.6), r * 0.75), (new(x, y, r * 1.1), r));
        if (flower is null) return;
        for (var i = 0; i < 6; i++)
        {
            var (px, py) = Seen(new(x + Between(-r, r), y - r * 0.4, Between(0.4, 1.7) * r));
            _pen.Disc(px, py, 0.7, flower);
        }
    }

    public void Woodpile(double x, double y, double length)
    {
        x = Put(x);
        At(x, y);
        for (var row = 0; row < 3; row++)
            for (var i = 0; i < length / 2.4 - row; i++)
            {
                var (px, py) = Seen(new(x + (i + row * 0.5) * 2.4 - length / 2, y, 1.2 + row * 2));
                _pen.Disc(px, py, 1.25, Tone("#7b5533", 0));
                _pen.Disc(px - 0.1, py - 0.1, 0.85, Tone("#d7ac72", 0.5));
            }
    }

    public void Fence(string color, params (double X, double Y)[] along)
    {
        for (var i = 0; i + 1 < along.Length; i++)
        {
            var (a, b) = ((X: Put(along[i].X), along[i].Y), (X: Put(along[i + 1].X), along[i + 1].Y));
            At((a.X + b.X) / 2, (a.Y + b.Y) / 2);
            var n = Math.Max(2, (int)(Math.Sqrt((b.X - a.X) * (b.X - a.X) + (b.Y - a.Y) * (b.Y - a.Y)) / 4));
            foreach (var z in (double[])[2, 4.2]) Pole(color, 0.8, new(a.X, a.Y, z), new(b.X, b.Y, z));
            for (var k = 0; k <= n; k++)
            {
                double x = a.X + (b.X - a.X) * k / n, y = a.Y + (b.Y - a.Y) * k / n;
                Pole(color, 1.1, new(x, y, 0), new(x, y, 5.4));
            }
        }
    }

    /// <summary>Washing on a line between two posts. It stands where it is written, swapped or not.</summary>
    public void Washing(double x, double y, params string[] cloths)
    {
        const double step = 3.1;
        double half = cloths.Length * step / 2 + 0.8;
        At(x, y).Pole(Wood, 1, new(x - half, y, 0), new(x - half, y, 9.4));
        Pole(Wood, 1, new(x + half, y, 0), new(x + half, y, 9.4));
        Pole("#d9cba8", 0.4, new(x - half, y, 9), new(x, y, 8.3), new(x + half, y, 9));
        for (var i = 0; i < cloths.Length; i++)
        {
            double left = x - half + 1 + i * step, low = Between(2.6, 5);
            Sheet(cloths[i], 0.15, new(left, y, 8.6), new(left + step * 0.8, y, 8.6), new(left + step * 0.86, y - 0.5, low), new(left + 0.1, y - 0.5, low + 0.3));
        }
    }

    /// <summary>A well: a ring of stone under a small roof. It stands where it is written, swapped or not.</summary>
    public void Well(double x, double y, string roof)
    {
        At(x, y).Round(x, y, "#a49c8e", [(3.1, 0), (3, 3.4)], 14);
        Ring(x, y, 3.05, 1.8, "#7d766b", 0.5);
        Round(x, y, "#c4bcac", [(3.4, 3.2), (3.4, 4), (2.4, 4)], 14, 1, false);
        Round(x, y, "#2b3a44", [(2.4, 4), (0, 4)], 14, 1, false);
        foreach (var side in (int[])[-1, 1]) Pole(Wood, 0.9, new(x + side * 2.8, y, 3.8), new(x + side * 2.8, y, 10));
        Pole(DarkWood, 0.8, new(x - 2.8, y, 8), new(x + 2.8, y, 8));
        Round(x, y, roof, [(4.4, 9.6), (0, 13)], 4 + 4, 1, false);
    }

    /// <summary>A pole with a cloth that hangs from it to the right.</summary>
    public void Banner(double x, double y, double from, double height, string color, double size = 8, string trim = Gold)
    {
        Pole(DarkWood, 1.1, new(x, y, from), new(x, y, from + height));
        var top = On(new(x, y, from + height - 0.6));
        Seen(new(x, y, from + height + 1));
        _pen.Shape([top, (top.X + size, top.Y + size * 0.12), (top.X + size * 0.72, top.Y + size * 0.34), (top.X + size, top.Y + size * 0.6), (top.X, top.Y + size * 0.5)], Tone(color, 0.55));
        _pen.Shape([top, (top.X + size * 0.3, top.Y + size * 0.04), (top.X + size * 0.3, top.Y + size * 0.52), (top.X, top.Y + size * 0.5)], Tone(color, -0.05));
        _pen.Disc(top.X, top.Y - 0.6, 1, trim);
    }
}

/// <summary>Writes the shapes of one part of a <see cref="HouseModel"/>. Shapes of one color that follow each other become one element.</summary>
internal sealed class HousePen
{
    private readonly StringBuilder _out = new(), _open = new();
    private string _style = "";

    /// <summary>A number in tenths, as short as SVG reads it.</summary>
    private static string N(double value) => Tenths((int)Math.Round(value * 10));

    private static string Tenths(int n)
    {
        if (n % 10 == 0) return (n / 10).ToString(CultureInfo.InvariantCulture);
        var (whole, part) = (Math.Abs(n) / 10, Math.Abs(n) % 10);
        return $"{(n < 0 ? "-" : "")}{(whole > 0 ? whole.ToString(CultureInfo.InvariantCulture) : "")}.{part}";
    }

    private void Style(string style)
    {
        if (style == _style) return;
        Close();
        _style = style;
    }

    private void Close()
    {
        if (_open.Length > 0) _out.Append("<path ").Append(_style).Append(" d=\"").Append(_open).Append("\"/>");
        _open.Clear();
    }

    /// <summary>A filled shape. A line of its own color, as thin as the drawing sets it (0.3), closes the seam to the shape beside it.</summary>
    public void Shape(IEnumerable<(double X, double Y)> points, string color, double opacity = 1)
    {
        Style(opacity < 1 ? $"fill=\"{color}\" opacity=\"{opacity.ToString(CultureInfo.InvariantCulture)}\"" : $"fill=\"{color}\" stroke=\"{color}\"");
        Points(points);
        _open.Append('z');
    }

    public void Line(IEnumerable<(double X, double Y)> points, string color, double width)
    {
        Style($"fill=\"none\" stroke=\"{color}\" stroke-width=\"{Math.Round(width, 2).ToString(CultureInfo.InvariantCulture)}\"");
        Points(points);
    }

    public void Disc(double x, double y, double r, string color, double opacity = 1)
    {
        Style(opacity < 1 ? $"fill=\"{color}\" opacity=\"{opacity.ToString(CultureInfo.InvariantCulture)}\"" : $"fill=\"{color}\"");
        _open.Append($"M{N(x - r)} {N(y)}a{N(r)} {N(r)} 0 1 0 {N(2 * r)} 0a{N(r)} {N(r)} 0 1 0 {N(-2 * r)} 0z");
    }

    private void Points(IEnumerable<(double X, double Y)> points)
    {
        // Every point but the first as its way from the one before it, which is shorter. The ways are those between the
        // rounded points, so no error adds up.
        var first = true;
        int px = 0, py = 0;
        foreach (var (x, y) in points)
        {
            int qx = (int)Math.Round(x * 10), qy = (int)Math.Round(y * 10);
            if (first) _open.Append('M').Append(Tenths(qx)).Append(' ').Append(Tenths(qy));
            else if (qx == px && qy == py) continue;
            else if (qx == px) _open.Append('v').Append(Tenths(qy - py));
            else if (qy == py) _open.Append('h').Append(Tenths(qx - px));
            else
            {
                var down = Tenths(qy - py);
                _open.Append('l').Append(Tenths(qx - px)).Append(down[0] == '-' ? "" : " ").Append(down);
            }
            (px, py, first) = (qx, qy, false);
        }
    }

    public override string ToString()
    {
        Close();
        _style = "";
        return _out.ToString();
    }
}
