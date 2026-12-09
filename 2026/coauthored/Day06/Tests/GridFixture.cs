using System.Runtime.InteropServices;
using System.Text;
using Xunit;

namespace Day06.Tests;

public enum IdStyle
{
    /// <summary>A shuffled 1..N*N.</summary>
    Dense,

    /// <summary>Distinct random IDs below one million.</summary>
    Sparse,

    /// <summary>Distinct random IDs over the whole int range, including 0 and int.MaxValue.</summary>
    Wide,
}

internal sealed record Placement(Anchor[] Anchors, int LightId, Point Expected);

/// <summary>
/// A seeded random square grid with its manual: arbitrary light IDs, wires listed from a random end
/// (or both), shuffled lines. It remembers each light's true lattice position as the oracle.
/// </summary>
internal sealed class GridFixture
{
    /// <summary>The eight symmetries of the lattice, written independently of the solver.</summary>
    public static readonly Func<Point, Point>[] Symmetries =
    [
        point => new Point(point.X, point.Y),
        point => new Point(-point.Y, point.X),
        point => new Point(-point.X, -point.Y),
        point => new Point(point.Y, -point.X),
        point => new Point(-point.X, point.Y),
        point => new Point(point.X, -point.Y),
        point => new Point(point.Y, point.X),
        point => new Point(-point.Y, -point.X),
    ];

    private readonly List<(int First, int Second)> wires;

    private GridFixture(string input, int side, Dictionary<int, Point> positions, List<(int First, int Second)> wires)
    {
        Input = input;
        Side = side;
        Positions = positions;
        this.wires = wires;
    }

    public string Input { get; }

    public int Side { get; }

    public Dictionary<int, Point> Positions { get; }

    /// <summary>The light at the center of an odd-sided grid.</summary>
    public int MiddleId => Positions.Single(entry => entry.Value == new Point((Side - 1) / 2, (Side - 1) / 2)).Key;

    public static GridFixture Create(
        Random random,
        int side,
        IdStyle style,
        bool listBothEnds = false,
        string newline = "\n",
        bool trailingNewline = false)
    {
        int[] ids = CreateIds(random, side * side, style);
        int[,] idAt = new int[side, side];
        Dictionary<int, Point> positions = [];
        int next = 0;
        for (int y = 0; y < side; y++)
        {
            for (int x = 0; x < side; x++)
            {
                idAt[x, y] = ids[next++];
                positions[idAt[x, y]] = new Point(x, y);
            }
        }

        List<(int First, int Second)> wires = [];
        Dictionary<int, List<int>> listings = [];
        for (int y = 0; y < side; y++)
        {
            for (int x = 0; x < side; x++)
            {
                if (x + 1 < side)
                {
                    wires.Add((idAt[x, y], idAt[x + 1, y]));
                }

                if (y + 1 < side)
                {
                    wires.Add((idAt[x, y], idAt[x, y + 1]));
                }
            }
        }

        foreach ((int first, int second) in wires)
        {
            (int from, int to) = random.Next(2) == 0 ? (first, second) : (second, first);
            Add(listings, from, to);
            if (listBothEnds)
            {
                Add(listings, to, from);
            }
        }

        List<int> sources = [.. listings.Keys];
        random.Shuffle(CollectionsMarshal.AsSpan(sources));
        StringBuilder text = new();
        for (int index = 0; index < sources.Count; index++)
        {
            List<int> targets = listings[sources[index]];
            random.Shuffle(CollectionsMarshal.AsSpan(targets));
            text.Append(sources[index]).Append('-').AppendJoin(',', targets);
            if (index < sources.Count - 1 || trailingNewline)
            {
                text.Append(newline);
            }
        }

        return new GridFixture(text.ToString(), side, positions, wires);
    }

    /// <summary>
    /// Anchors three non-collinear lights at their true positions under one symmetry and shift, and picks a
    /// light to ask for. Three non-collinear anchors always have a unique orientation.
    /// </summary>
    public Placement Place(Random random, int symmetryIndex)
    {
        Func<Point, Point> symmetry = Symmetries[symmetryIndex % Symmetries.Length];
        Point shift = new(random.Next(-60, 61), random.Next(-60, 61));

        Point Move(Point point)
        {
            Point turned = symmetry(point);
            return new Point(turned.X + shift.X, turned.Y + shift.Y);
        }

        int[] ids = [.. Positions.Keys];
        int[] chosen;
        while (true)
        {
            random.Shuffle(ids);
            chosen = ids[..3];
            Point a = Positions[chosen[0]];
            Point b = Positions[chosen[1]];
            Point c = Positions[chosen[2]];
            long cross = ((long)(b.X - a.X) * (c.Y - a.Y)) - ((long)(b.Y - a.Y) * (c.X - a.X));
            if (cross != 0)
            {
                break;
            }
        }

        Anchor[] anchors = [.. chosen.Select(id => new Anchor(id, Move(Positions[id])))];
        int light = ids[random.Next(ids.Length)];
        return new Placement(anchors, light, Move(Positions[light]));
    }

    /// <summary>
    /// A 5x5 grid (light IDs 1..25, row by row) whose row 2 is rewired by a 2-switch: (0,2)-(1,2) and (3,2)-(4,2)
    /// become (0,2)-(3,2) and (1,2)-(4,2). The light, wire and degree counts still fit a grid and a row sweep still finds
    /// one unplaced neighbor per light, but two wires are three steps long.
    /// </summary>
    public static string RewiredFiveByFive()
    {
        static int Id(int x, int y) => 1 + (y * 5) + x;

        List<(int First, int Second)> wires = [];
        for (int y = 0; y < 5; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                if (x + 1 < 5)
                {
                    wires.Add((Id(x, y), Id(x + 1, y)));
                }

                if (y + 1 < 5)
                {
                    wires.Add((Id(x, y), Id(x, y + 1)));
                }
            }
        }

        wires.Remove((Id(0, 2), Id(1, 2)));
        wires.Remove((Id(3, 2), Id(4, 2)));
        wires.Add((Id(0, 2), Id(3, 2)));
        wires.Add((Id(1, 2), Id(4, 2)));
        return string.Join('\n', wires
            .GroupBy(wire => wire.First)
            .Select(group => $"{group.Key}-{string.Join(',', group.Select(wire => wire.Second))}"));
    }

    /// <summary>The graph center by definition: the unique light with the smallest eccentricity.</summary>
    public int MiddleByEccentricity()
    {
        Dictionary<int, List<int>> adjacency = [];
        foreach ((int first, int second) in wires)
        {
            Add(adjacency, first, second);
            Add(adjacency, second, first);
        }

        int bestId = -1;
        int best = int.MaxValue;
        bool tied = false;
        foreach (int start in adjacency.Keys)
        {
            Dictionary<int, int> distance = new() { [start] = 0 };
            Queue<int> queue = new([start]);
            int eccentricity = 0;
            while (queue.TryDequeue(out int light))
            {
                foreach (int neighbor in adjacency[light])
                {
                    if (distance.TryAdd(neighbor, distance[light] + 1))
                    {
                        eccentricity = distance[neighbor];
                        queue.Enqueue(neighbor);
                    }
                }
            }

            if (eccentricity < best)
            {
                best = eccentricity;
                bestId = start;
                tied = false;
            }
            else if (eccentricity == best)
            {
                tied = true;
            }
        }

        Assert.False(tied, "The grid has several lights with the smallest eccentricity.");
        return bestId;
    }

    private static int[] CreateIds(Random random, int count, IdStyle style)
    {
        HashSet<int> unique = [];
        switch (style)
        {
            case IdStyle.Dense:
                for (int id = 1; id <= count; id++)
                {
                    unique.Add(id);
                }

                break;
            case IdStyle.Sparse:
                while (unique.Count < count)
                {
                    unique.Add(random.Next(1, 1_000_000));
                }

                break;
            default:
                unique.Add(0);
                unique.Add(int.MaxValue);
                while (unique.Count < count)
                {
                    unique.Add(random.Next());
                }

                break;
        }

        int[] ids = [.. unique];
        random.Shuffle(ids);
        return ids;
    }

    private static void Add(Dictionary<int, List<int>> lists, int key, int value)
    {
        if (!lists.TryGetValue(key, out List<int>? list))
        {
            list = [];
            lists[key] = list;
        }

        list.Add(value);
    }
}
