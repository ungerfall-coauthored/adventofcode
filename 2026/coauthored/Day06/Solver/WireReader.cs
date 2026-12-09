namespace Day06;

internal readonly record struct Wire(int From, int To);

/// <summary>
/// Streams the wires of an instruction manual (<c>ID-ID[,ID...]</c> per line) without allocating.
/// Surrounding whitespace and LF or CRLF line endings are accepted; blank interior lines,
/// missing or empty IDs, non-digits, IDs above <see cref="int.MaxValue"/> and self-wires are rejected.
/// </summary>
internal ref struct WireReader
{
    private ReadOnlySpan<char> remainingLines;
    private ReadOnlySpan<char> remainingTargets;
    private bool hasLines;
    private bool hasTargets;
    private int source;

    public WireReader(string input)
    {
        ReadOnlySpan<char> text = input.AsSpan().Trim();
        if (text.IsEmpty)
        {
            throw new FormatException("The input contains no wires.");
        }

        remainingLines = text;
        remainingTargets = default;
        hasLines = true;
        hasTargets = false;
        source = 0;
        Current = default;
    }

    public Wire Current { get; private set; }

    /// <summary>Upper bound of the wire listings, halved: a square grid has about two wires per light.</summary>
    public static int EstimateLights(string input)
    {
        ReadOnlySpan<char> text = input;
        int listings = text.Count('\n') + 1 + text.Count(',');
        return (listings / 2) + 4;
    }

    public readonly WireReader GetEnumerator() => this;

    public bool MoveNext()
    {
        if (!hasTargets)
        {
            if (!hasLines)
            {
                return false;
            }

            ReadLine();
        }

        int comma = remainingTargets.IndexOf(',');
        ReadOnlySpan<char> token;
        if (comma < 0)
        {
            token = remainingTargets;
            remainingTargets = default;
            hasTargets = false;
        }
        else
        {
            token = remainingTargets[..comma];
            remainingTargets = remainingTargets[(comma + 1)..];
        }

        int target = ParseId(token);
        if (target == source)
        {
            throw new FormatException($"Light {source} cannot be wired to itself.");
        }

        Current = new Wire(source, target);
        return true;
    }

    private void ReadLine()
    {
        int newline = remainingLines.IndexOf('\n');
        ReadOnlySpan<char> line;
        if (newline < 0)
        {
            line = remainingLines;
            remainingLines = default;
            hasLines = false;
        }
        else
        {
            line = remainingLines[..newline];
            remainingLines = remainingLines[(newline + 1)..];
        }

        line = line.TrimEnd('\r');
        int dash = line.IndexOf('-');
        if (dash < 0)
        {
            throw new FormatException("Each line must hold a light ID, a dash, and the connected light IDs.");
        }

        source = ParseId(line[..dash]);
        remainingTargets = line[(dash + 1)..];
        hasTargets = true;
    }

    // Digits only: at most ten of them, accumulated in a long, cannot overflow before the range check.
    private static int ParseId(ReadOnlySpan<char> text)
    {
        if (text.IsEmpty || text.Length > 10)
        {
            throw new FormatException("Light IDs must be non-negative 32-bit integers.");
        }

        long value = 0;
        foreach (char character in text)
        {
            // Wrapping is intended: characters below '0' become huge and fail the digit check.
            uint digit = unchecked((uint)(character - '0'));
            if (digit > 9)
            {
                throw new FormatException("Light IDs must be non-negative 32-bit integers.");
            }

            value = (value * 10) + digit;
        }

        if (value > int.MaxValue)
        {
            throw new FormatException("Light IDs must be non-negative 32-bit integers.");
        }

        return (int)value;
    }
}
