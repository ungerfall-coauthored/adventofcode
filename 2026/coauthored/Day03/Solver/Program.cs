using System.Globalization;

namespace Day03;

public static class Program
{
    public static int Main(string[] args) => Run(args, Console.Out, Console.Error);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        try
        {
            if (args.Length == 0)
            {
                throw new ArgumentException("Usage: Solver INPUT [--expect PART1 PART2] [--output OUTPUT]");
            }

            string? outputPath = null;
            (long Part1, long Part2)? expected = null;
            for (int index = 1; index < args.Length;)
            {
                if (args[index] == "--output" && index + 1 < args.Length && outputPath is null)
                {
                    outputPath = args[index + 1];
                    index += 2;
                }
                else if (args[index] == "--expect" && index + 2 < args.Length && expected is null)
                {
                    expected = (
                        long.Parse(args[index + 1], CultureInfo.InvariantCulture),
                        long.Parse(args[index + 2], CultureInfo.InvariantCulture));
                    index += 3;
                }
                else
                {
                    throw new ArgumentException("Invalid or duplicate option.");
                }
            }

            string input = File.ReadAllText(args[0]);
            long part1 = SquareSolver.Part1GridScan(input);
            long part2 = SquareSolver.Part2GridScan(input);
            if (SquareSolver.Part1RowBitsets(input) != part1 ||
                SquareSolver.Part1TreePairs(input) != part1 ||
                SquareSolver.Part2VectorBitsets(input) != part2 ||
                SquareSolver.Part2TreePairs(input) != part2)
            {
                throw new InvalidOperationException("Solver variants disagree.");
            }

            if (expected is { } known && known != (part1, part2))
            {
                throw new InvalidOperationException($"Expected {known.Part1}/{known.Part2}; computed {part1}/{part2}.");
            }

            if (outputPath is not null)
            {
                AnswerWriter.Write(args[0], outputPath, part1, part2);
            }

            output.WriteLine(part1.ToString(CultureInfo.InvariantCulture));
            output.WriteLine(part2.ToString(CultureInfo.InvariantCulture));
            return 0;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or FormatException or
                                          OverflowException or InvalidOperationException or UnauthorizedAccessException or
                                          PlatformNotSupportedException)
        {
            error.WriteLine(exception.Message);
            return 1;
        }
    }
}
