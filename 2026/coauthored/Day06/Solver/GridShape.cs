namespace Day06;

/// <summary>Cheap necessary conditions for "the wires form a square grid", shared by every variant.</summary>
internal static class GridShape
{
    /// <summary>
    /// Returns the side length of the square grid, or throws when the light count, wire count or
    /// degree profile (4 corners of degree 2, 4(side-2) edge lights of degree 3, (side-2)^2 inner
    /// lights of degree 4) is impossible for a grid.
    /// </summary>
    public static int Validate(int lights, long wires, int degree2, int degree3, int degree4)
    {
        int side = IntegerSquareRoot(lights);
        if (side < 2 || (long)side * side != lights)
        {
            throw new InvalidOperationException($"{lights} lights cannot form a square grid.");
        }

        long inner = (long)(side - 2) * (side - 2);
        if (degree2 != 4 ||
            degree3 != 4L * (side - 2) ||
            degree4 != inner ||
            wires != 2L * side * (side - 1))
        {
            throw NotAGrid();
        }

        return side;
    }

    public static InvalidOperationException NotAGrid() => new("The wires do not describe a square grid.");

    /// <summary>
    /// A light's position from its distances to two corners that share a side: with corners A = (0, 0) and
    /// B = (side - 1, 0), a light at (x, y) is x + y from A and (side - 1 - x) + y from B.
    /// </summary>
    public static Point Trilaterate(int fromA, int fromB, int side)
    {
        int twiceX = fromA - fromB + side - 1;
        if (twiceX < 0 || (twiceX & 1) != 0)
        {
            throw NotAGrid();
        }

        int x = twiceX / 2;
        int y = fromA - x;
        if (x >= side || y < 0 || y >= side)
        {
            throw NotAGrid();
        }

        return new Point(x, y);
    }

    /// <summary>A grid has one middle light only when its side is odd.</summary>
    public static void RequireOddSide(int side)
    {
        if (side % 2 == 0)
        {
            throw new InvalidOperationException("A grid with an even side has no single middle light.");
        }
    }

    /// <summary>Requires at least two anchor lights with distinct IDs.</summary>
    public static void RequireAnchors(ReadOnlySpan<Anchor> anchors)
    {
        if (anchors.Length < 2)
        {
            throw new ArgumentException("At least two anchor lights are required.", nameof(anchors));
        }

        for (int first = 0; first < anchors.Length; first++)
        {
            for (int second = first + 1; second < anchors.Length; second++)
            {
                if (anchors[first].Id == anchors[second].Id)
                {
                    throw new ArgumentException($"Light {anchors[first].Id} is anchored more than once.", nameof(anchors));
                }
            }
        }
    }

    public static ArgumentException UnknownLight(int id) => new($"Light {id} does not exist.");

    private static int IntegerSquareRoot(int value)
    {
        int root = (int)Math.Sqrt(value);
        while ((long)root * root > value)
        {
            root--;
        }

        while ((long)(root + 1) * (root + 1) <= value)
        {
            root++;
        }

        return root;
    }
}
