using System.Globalization;

namespace Day06;

/// <summary>A lattice coordinate; the part 2 answer is written as <c>X,Y</c>.</summary>
public readonly record struct Point(int X, int Y)
{
    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{X},{Y}");

    public static Point Parse(string text)
    {
        ReadOnlySpan<char> value = text;
        int comma = value.IndexOf(',');
        if (comma < 0 ||
            !int.TryParse(value[..comma], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int x) ||
            !int.TryParse(value[(comma + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int y))
        {
            throw new FormatException("A point must be written as X,Y.");
        }

        return new Point(x, y);
    }
}

/// <summary>A light that must be placed at a required coordinate, written as <c>ID=X,Y</c>.</summary>
public readonly record struct Anchor(int Id, Point Position)
{
    public static Anchor Parse(string text)
    {
        int equals = text.IndexOf('=');
        if (equals < 0 ||
            !int.TryParse(text.AsSpan(0, equals), NumberStyles.None, CultureInfo.InvariantCulture, out int id))
        {
            throw new FormatException("An anchor must be written as ID=X,Y.");
        }

        return new Anchor(id, Point.Parse(text[(equals + 1)..]));
    }
}
