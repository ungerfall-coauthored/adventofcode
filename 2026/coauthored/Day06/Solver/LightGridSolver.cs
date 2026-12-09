namespace Day06;

/// <summary>
/// Day 6: the lights form a square grid whose wires are given in arbitrary order.
/// Part 1 finds the middle light; part 2 orients the grid from three anchored lights and locates another.
/// Every method has an input overload (parse and solve) and a pre-parsed overload (solve only).
/// For V lights, the grid has fewer than 2V wires, so all linear bounds below are O(V) in the wire count too.
/// </summary>
public static class LightGridSolver
{
    private static InvalidOperationException NotAGrid => GridShape.NotAGrid();

    // ---------------------------------------------------------------- part 1

    /// <summary>Hash sets, repeatedly peeling the outer ring. O(V * sqrt(V)) time, O(V) space.</summary>
    public static int Part1HashLayers(string input) => Part1HashLayers(HashGraph.Parse(input));

    /// <summary>Flat arrays, one breadth-first search inward from the border. O(V) time and space.</summary>
    public static int Part1BoundaryBfs(string input) => Part1BoundaryBfs(LightGraph.Parse(input));

    /// <summary>Flat arrays, two breadth-first searches from adjacent corners. O(V) time and space.</summary>
    public static int Part1CornerDistances(string input) => Part1CornerDistances(LightGraph.Parse(input));

    public static int Part1HashLayers(HashGraph graph)
    {
        GridShape.RequireOddSide(graph.Side);
        Dictionary<int, HashSet<int>> adjacency = graph.Adjacency;
        HashSet<int> remaining = new(adjacency.Keys);
        List<int> border = [];
        while (remaining.Count > 1)
        {
            border.Clear();
            foreach (int light in remaining)
            {
                int degree = 0;
                foreach (int neighbor in adjacency[light])
                {
                    if (remaining.Contains(neighbor))
                    {
                        degree++;
                    }
                }

                if (degree < LightGraph.MaxDegree)
                {
                    border.Add(light);
                }
            }

            if (border.Count == 0 || border.Count == remaining.Count)
            {
                throw NotAGrid;
            }

            foreach (int light in border)
            {
                remaining.Remove(light);
            }
        }

        return remaining.Single();
    }

    // The outer ring is every light with fewer than four wires. A multi-source search inward reaches the
    // middle light last, alone in the final level, because its distance to the border, (side - 1) / 2,
    // is attained nowhere else on an odd-sided grid.
    public static int Part1BoundaryBfs(LightGraph graph)
    {
        GridShape.RequireOddSide(graph.Side);
        int[] queue = new int[graph.Count];
        bool[] seen = new bool[graph.Count];
        int tail = 0;
        for (int index = 0; index < graph.Count; index++)
        {
            if (graph.Degree(index) < LightGraph.MaxDegree)
            {
                seen[index] = true;
                queue[tail++] = index;
            }
        }

        int head = 0;
        int levelStart = 0;
        int levelEnd = 0;
        while (head < tail)
        {
            levelStart = head;
            levelEnd = tail;
            while (head < levelEnd)
            {
                foreach (int neighbor in graph.Neighbors(queue[head++]))
                {
                    if (!seen[neighbor])
                    {
                        seen[neighbor] = true;
                        queue[tail++] = neighbor;
                    }
                }
            }
        }

        if (tail != graph.Count || levelEnd - levelStart != 1)
        {
            throw NotAGrid;
        }

        return graph.IdOf(queue[levelStart]);
    }

    // With corners A and B at opposite ends of one side, a light at (x, y) is x + y from A and
    // (side - 1 - x) + y from B. Both equal side - 1 only at x = y = (side - 1) / 2: the middle.
    public static int Part1CornerDistances(LightGraph graph)
    {
        GridShape.RequireOddSide(graph.Side);
        CornerFrame corners = CornerFrame.Create(graph);
        int target = graph.Side - 1;
        int middle = -1;
        for (int index = 0; index < graph.Count; index++)
        {
            if (corners.FromA[index] == target && corners.FromB[index] == target)
            {
                if (middle >= 0)
                {
                    throw NotAGrid;
                }

                middle = index;
            }
        }

        return middle >= 0 ? graph.IdOf(middle) : throw NotAGrid;
    }

    // ---------------------------------------------------------------- part 2

    /// <summary>Hash sets and dictionaries, two breadth-first searches. O(V) expected time, O(V) space.</summary>
    public static Point Part2HashBfs(string input, ReadOnlySpan<Anchor> anchors, int lightId) =>
        Part2HashBfs(HashGraph.Parse(input), anchors, lightId);

    /// <summary>Flat arrays, two breadth-first searches. O(V) time and space.</summary>
    public static Point Part2CornerBfs(string input, ReadOnlySpan<Anchor> anchors, int lightId) =>
        Part2CornerBfs(LightGraph.Parse(input), anchors, lightId);

    /// <summary>Flat arrays, a boundary walk plus a row-by-row sweep without a queue. O(V) time and space.</summary>
    public static Point Part2RowSweep(string input, ReadOnlySpan<Anchor> anchors, int lightId) =>
        Part2RowSweep(LightGraph.Parse(input), anchors, lightId);

    public static Point Part2HashBfs(HashGraph graph, ReadOnlySpan<Anchor> anchors, int lightId)
    {
        GridShape.RequireAnchors(anchors);
        Dictionary<int, HashSet<int>> adjacency = graph.Adjacency;
        foreach (Anchor anchor in anchors)
        {
            RequireLight(adjacency, anchor.Id);
        }

        RequireLight(adjacency, lightId);

        int side = graph.Side;
        int cornerA = FirstCorner(adjacency, null, side);
        Dictionary<int, int> fromA = Distances(adjacency, cornerA);
        int cornerB = FirstCorner(adjacency, fromA, side);
        Dictionary<int, int> fromB = Distances(adjacency, cornerB);

        Point[] frame = new Point[anchors.Length];
        for (int index = 0; index < anchors.Length; index++)
        {
            int id = anchors[index].Id;
            frame[index] = GridShape.Trilaterate(fromA[id], fromB[id], side);
        }

        return Orientation.Resolve(anchors, frame, GridShape.Trilaterate(fromA[lightId], fromB[lightId], side));
    }

    public static Point Part2CornerBfs(LightGraph graph, ReadOnlySpan<Anchor> anchors, int lightId)
    {
        GridShape.RequireAnchors(anchors);
        int[] anchorIndexes = RequireLights(graph, anchors);
        int lightIndex = RequireLight(graph, lightId);

        CornerFrame corners = CornerFrame.Create(graph);
        Point[] frame = new Point[anchors.Length];
        for (int index = 0; index < anchors.Length; index++)
        {
            frame[index] = corners.Locate(anchorIndexes[index]);
        }

        return Orientation.Resolve(anchors, frame, corners.Locate(lightIndex));
    }

    // Walk one side from a corner to learn the first row; each light of the next row is then the only
    // not-yet-placed neighbor of the light above it. The result is verified: every wire must join two
    // cells one step apart, and with 2 * side * (side - 1) distinct wires that is exactly the grid.
    public static Point Part2RowSweep(LightGraph graph, ReadOnlySpan<Anchor> anchors, int lightId)
    {
        GridShape.RequireAnchors(anchors);
        int[] anchorIndexes = RequireLights(graph, anchors);
        int lightIndex = RequireLight(graph, lightId);

        int[] cells = LayOutRows(graph);
        Point[] frame = new Point[anchors.Length];
        for (int index = 0; index < anchors.Length; index++)
        {
            frame[index] = CellPoint(cells[anchorIndexes[index]]);
        }

        return Orientation.Resolve(anchors, frame, CellPoint(cells[lightIndex]));
    }

    // ---------------------------------------------------------------- helpers

    private static int[] RequireLights(LightGraph graph, ReadOnlySpan<Anchor> anchors)
    {
        int[] indexes = new int[anchors.Length];
        for (int index = 0; index < anchors.Length; index++)
        {
            indexes[index] = RequireLight(graph, anchors[index].Id);
        }

        return indexes;
    }

    private static int RequireLight(LightGraph graph, int id)
    {
        int index = graph.IndexOf(id);
        return index >= 0 ? index : throw GridShape.UnknownLight(id);
    }

    private static void RequireLight(Dictionary<int, HashSet<int>> adjacency, int id)
    {
        if (!adjacency.ContainsKey(id))
        {
            throw GridShape.UnknownLight(id);
        }
    }

    // First corner (degree 2) in input order. With a previous search from corner A, the first corner exactly
    // side - 1 steps from it instead: the corner at the end of a neighboring side.
    private static int FirstCorner(Dictionary<int, HashSet<int>> adjacency, Dictionary<int, int>? fromA, int side)
    {
        foreach ((int id, HashSet<int> neighbors) in adjacency)
        {
            if (neighbors.Count == 2 && (fromA is null || fromA[id] == side - 1))
            {
                return id;
            }
        }

        throw NotAGrid;
    }

    private static Dictionary<int, int> Distances(Dictionary<int, HashSet<int>> adjacency, int source)
    {
        Dictionary<int, int> distance = new(adjacency.Count) { [source] = 0 };
        Queue<int> queue = new();
        queue.Enqueue(source);
        while (queue.TryDequeue(out int light))
        {
            int next = distance[light] + 1;
            foreach (int neighbor in adjacency[light])
            {
                if (distance.TryAdd(neighbor, next))
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return distance.Count == adjacency.Count ? distance : throw NotAGrid;
    }

    private static int[] Distances(LightGraph graph, int source, int[] queue)
    {
        int[] distance = new int[graph.Count];
        Array.Fill(distance, -1);
        distance[source] = 0;
        queue[0] = source;
        int head = 0;
        int tail = 1;
        while (head < tail)
        {
            int light = queue[head++];
            int next = distance[light] + 1;
            foreach (int neighbor in graph.Neighbors(light))
            {
                if (distance[neighbor] < 0)
                {
                    distance[neighbor] = next;
                    queue[tail++] = neighbor;
                }
            }
        }

        return tail == graph.Count ? distance : throw NotAGrid;
    }

    // Packs (row, column) into one int; a side never exceeds 46,340 because the light count is an int.
    private static int Cell(int row, int column) => (row << 16) | column;

    private static Point CellPoint(int cell) => new(cell & 0xFFFF, cell >>> 16);

    private static int[] LayOutRows(LightGraph graph)
    {
        int side = graph.Side;
        int[] cells = new int[graph.Count];
        bool[] placed = new bool[graph.Count];
        int[] row = new int[side];
        int[] nextRow = new int[side];

        int corner = 0;
        while (graph.Degree(corner) != 2)
        {
            corner++;
        }

        row[0] = corner;
        placed[corner] = true;
        int previous = corner;
        int current = graph.Neighbors(corner)[0];
        for (int column = 1; column < side; column++)
        {
            if (placed[current])
            {
                throw NotAGrid;
            }

            row[column] = current;
            placed[current] = true;
            cells[current] = Cell(0, column);
            if (column == side - 1)
            {
                break;
            }

            int following = -1;
            foreach (int neighbor in graph.Neighbors(current))
            {
                if (neighbor != previous && graph.Degree(neighbor) < LightGraph.MaxDegree)
                {
                    if (following >= 0)
                    {
                        throw NotAGrid;
                    }

                    following = neighbor;
                }
            }

            previous = current;
            current = following >= 0 ? following : throw NotAGrid;
        }

        if (graph.Degree(row[side - 1]) != 2)
        {
            throw NotAGrid;
        }

        for (int rowIndex = 1; rowIndex < side; rowIndex++)
        {
            for (int column = 0; column < side; column++)
            {
                int below = -1;
                foreach (int neighbor in graph.Neighbors(row[column]))
                {
                    if (!placed[neighbor])
                    {
                        if (below >= 0)
                        {
                            throw NotAGrid;
                        }

                        below = neighbor;
                    }
                }

                if (below < 0)
                {
                    throw NotAGrid;
                }

                placed[below] = true;
                cells[below] = Cell(rowIndex, column);
                nextRow[column] = below;
            }

            (row, nextRow) = (nextRow, row);
        }

        for (int index = 0; index < graph.Count; index++)
        {
            Point from = CellPoint(cells[index]);
            foreach (int neighbor in graph.Neighbors(index))
            {
                Point to = CellPoint(cells[neighbor]);
                if (Math.Abs(from.X - to.X) + Math.Abs(from.Y - to.Y) != 1)
                {
                    throw NotAGrid;
                }
            }
        }

        return cells;
    }

    /// <summary>Distances from two corners that share a side, which together fix every light's position.</summary>
    private readonly struct CornerFrame
    {
        private readonly int side;

        private CornerFrame(int side, int[] fromA, int[] fromB)
        {
            this.side = side;
            FromA = fromA;
            FromB = fromB;
        }

        public int[] FromA { get; }

        public int[] FromB { get; }

        public static CornerFrame Create(LightGraph graph)
        {
            int[] queue = new int[graph.Count];
            int cornerA = 0;
            while (graph.Degree(cornerA) != 2)
            {
                cornerA++;
            }

            int[] fromA = Distances(graph, cornerA, queue);
            int cornerB = 0;
            while (graph.Degree(cornerB) != 2 || fromA[cornerB] != graph.Side - 1)
            {
                if (++cornerB == graph.Count)
                {
                    throw NotAGrid;
                }
            }

            return new CornerFrame(graph.Side, fromA, Distances(graph, cornerB, queue));
        }

        public Point Locate(int index) => GridShape.Trilaterate(FromA[index], FromB[index], side);
    }
}
