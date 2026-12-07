namespace Day04;

public static class BarcodeSolver
{
    public static long Part1PeriodScan(string input)
    {
        long total = 0;
        foreach (string barcode in Parse(input))
        {
            total += MinimumPeriodByResidues(barcode);
        }

        return total;
    }

    public static long Part1ConflictSieve(string input)
    {
        long total = 0;
        foreach (string barcode in Parse(input))
        {
            total += MinimumPeriodByConflictSieve(barcode);
        }

        return total;
    }

    public static int Part2PeriodScan(string input) =>
        MinimumPeriodByResidues(string.Concat(Parse(input)));

    public static int Part2ConflictSieve(string input) =>
        MinimumPeriodByConflictSieve(string.Concat(Parse(input)));

    private static int MinimumPeriodByResidues(string barcode)
    {
        byte[] colorsByResidue = new byte[barcode.Length];
        for (int period = 1; period <= barcode.Length; period++)
        {
            Array.Clear(colorsByResidue, 0, period);
            int residue = 0;
            bool compatible = true;
            for (int index = 0; index < barcode.Length; index++)
            {
                char color = barcode[index];
                if (color != '?')
                {
                    byte code = ColorCode(color);
                    byte previous = colorsByResidue[residue];
                    if (previous != 0 && previous != code)
                    {
                        compatible = false;
                        break;
                    }

                    colorsByResidue[residue] = code;
                }

                residue++;
                if (residue == period)
                {
                    residue = 0;
                }
            }

            if (compatible)
            {
                return period;
            }
        }

        throw new InvalidOperationException("A barcode must have a compatible period.");
    }

    private static int MinimumPeriodByConflictSieve(string barcode)
    {
        int length = barcode.Length;
        int wordsPerColor = length / 64 + (length % 64 == 0 ? 0 : 1);
        ulong[] colorPositions = new ulong[6 * wordsPerColor];
        for (int index = 0; index < length; index++)
        {
            char color = barcode[index];
            if (color != '?')
            {
                int colorIndex = ColorCode(color) - 1;
                colorPositions[colorIndex * wordsPerColor + (index >> 6)] |= 1UL << (index & 63);
            }
        }

        bool[] forbidden = new bool[length + 1];
        for (int distance = 1; distance < length; distance++)
        {
            bool conflict = false;
            for (int firstColor = 0; firstColor < 6 && !conflict; firstColor++)
            {
                for (int secondColor = firstColor + 1; secondColor < 6 && !conflict; secondColor++)
                {
                    conflict =
                        HasShiftedIntersection(colorPositions, wordsPerColor, firstColor, secondColor, distance) ||
                        HasShiftedIntersection(colorPositions, wordsPerColor, secondColor, firstColor, distance);
                }
            }

            if (conflict)
            {
                for (int divisor = 1; divisor <= distance / divisor; divisor++)
                {
                    if (distance % divisor == 0)
                    {
                        forbidden[divisor] = true;
                        forbidden[distance / divisor] = true;
                    }
                }
            }
        }

        for (int period = 1; period <= length; period++)
        {
            if (!forbidden[period])
            {
                return period;
            }
        }

        throw new InvalidOperationException("A barcode must have a compatible period.");
    }

    private static bool HasShiftedIntersection(
        ReadOnlySpan<ulong> positions,
        int wordsPerColor,
        int firstColor,
        int secondColor,
        int distance)
    {
        int firstOffset = firstColor * wordsPerColor;
        int secondOffset = secondColor * wordsPerColor;
        int wordOffset = distance >> 6;
        int bitOffset = distance & 63;
        for (int word = 0; word + wordOffset < wordsPerColor; word++)
        {
            int source = word + wordOffset;
            ulong shifted = positions[secondOffset + source] >> bitOffset;
            if (bitOffset != 0 && source + 1 < wordsPerColor)
            {
                shifted |= positions[secondOffset + source + 1] << (64 - bitOffset);
            }

            if ((positions[firstOffset + word] & shifted) != 0)
            {
                return true;
            }
        }

        return false;
    }

    private static string[] Parse(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        List<string> barcodes = [];
        int lineNumber = 1;
        int start = 0;
        while (start < input.Length)
        {
            int newline = input.IndexOf('\n', start);
            int end = newline < 0 ? input.Length : newline;
            ReadOnlySpan<char> line = input.AsSpan(start, end - start);
            if (newline >= 0 && !line.IsEmpty && line[^1] == '\r')
            {
                line = line[..^1];
            }

            if (line.IsEmpty)
            {
                throw new FormatException($"Barcode on line {lineNumber} is empty.");
            }

            for (int column = 0; column < line.Length; column++)
            {
                if (line[column] != '?' && ColorCodeOrZero(line[column]) == 0)
                {
                    throw new FormatException($"Invalid color on line {lineNumber}, column {column + 1}.");
                }
            }

            barcodes.Add(line.ToString());
            if (newline < 0)
            {
                break;
            }

            start = newline + 1;
            lineNumber++;
        }

        if (barcodes.Count == 0)
        {
            throw new FormatException("Input must contain at least one barcode.");
        }

        return [.. barcodes];
    }

    private static byte ColorCode(char color) => ColorCodeOrZero(color) is byte code and not 0
        ? code
        : throw new FormatException($"Unknown barcode color '{color}'.");

    private static byte ColorCodeOrZero(char color) => color switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
        _ => 0,
    };
}
