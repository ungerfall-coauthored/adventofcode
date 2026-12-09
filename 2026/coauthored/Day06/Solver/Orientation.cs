namespace Day06;

/// <summary>
/// Finds the rotation or reflection of the square lattice (one of its eight symmetries) followed by the
/// translation that places the anchor lights at their required coordinates, then maps another light.
/// </summary>
public static class Orientation
{
    // x' = a*x + b*y and y' = c*x + d*y for the four rotations and four reflections.
    private static readonly (int A, int B, int C, int D)[] Symmetries =
    [
        (1, 0, 0, 1),
        (0, -1, 1, 0),
        (-1, 0, 0, -1),
        (0, 1, -1, 0),
        (-1, 0, 0, 1),
        (1, 0, 0, -1),
        (0, 1, 1, 0),
        (0, -1, -1, 0),
    ];

    /// <summary>
    /// Maps <paramref name="query"/> given the anchors' coordinates in an arbitrarily oriented
    /// <paramref name="frame"/> (<c>frame[i]</c> belongs to <c>anchors[i]</c>). Lattice spacing is one unit.
    /// Fails when no symmetry fits the anchors, or when several do and the answer would be ambiguous
    /// (for example anchors lying on one horizontal, vertical or diagonal line).
    /// </summary>
    public static Point Resolve(ReadOnlySpan<Anchor> anchors, ReadOnlySpan<Point> frame, Point query)
    {
        if (anchors.Length < 2 || anchors.Length != frame.Length)
        {
            throw new ArgumentException("Every anchor needs a frame coordinate, and at least two anchors are required.");
        }

        int matches = 0;
        Point answer = default;
        foreach ((int a, int b, int c, int d) in Symmetries)
        {
            Point origin = Apply(a, b, c, d, frame[0]);
            int shiftX = anchors[0].Position.X - origin.X;
            int shiftY = anchors[0].Position.Y - origin.Y;
            bool fits = true;
            for (int index = 1; index < anchors.Length && fits; index++)
            {
                Point mapped = Apply(a, b, c, d, frame[index]);
                fits = mapped.X + shiftX == anchors[index].Position.X &&
                       mapped.Y + shiftY == anchors[index].Position.Y;
            }

            if (!fits)
            {
                continue;
            }

            matches++;
            Point moved = Apply(a, b, c, d, query);
            answer = new Point(moved.X + shiftX, moved.Y + shiftY);
        }

        return matches switch
        {
            1 => answer,
            0 => throw new InvalidOperationException(
                "No rotation or reflection places the anchor lights at the requested coordinates."),
            _ => throw new InvalidOperationException(
                "The anchor lights do not determine a unique orientation of the grid."),
        };
    }

    private static Point Apply(int a, int b, int c, int d, Point point) =>
        new((a * point.X) + (b * point.Y), (c * point.X) + (d * point.Y));
}
