using System.Globalization;

namespace Day01;

public static class Program
{
    public static int Main(string[] args)
    {
        try
        {
            if (args.Length == 0)
            {
                throw new ArgumentException("Usage: Solver INPUT [--expect PART1 PART2] [--output OUTPUT]");
            }

            string? output = null;
            (long Part1, long Part2)? expected = null;
            for (int i = 1; i < args.Length;)
            {
                if (args[i] == "--output" && i + 1 < args.Length && output is null)
                {
                    output = args[i + 1];
                    i += 2;
                }
                else if (args[i] == "--expect" && i + 2 < args.Length && expected is null)
                {
                    expected = (long.Parse(args[i + 1], CultureInfo.InvariantCulture), long.Parse(args[i + 2], CultureInfo.InvariantCulture));
                    i += 3;
                }
                else
                {
                    throw new ArgumentException("Invalid or duplicate option.");
                }
            }

            string input = File.ReadAllText(args[0]);
            long part1 = FrequencySolver.DictionaryTopThree(input, leastCommon: false);
            long part2 = FrequencySolver.DictionaryTopThree(input, leastCommon: true);
            foreach (bool least in new[] { false, true })
            {
                long answer = least ? part2 : part1;
                if (FrequencySolver.Sorted(input, least) != answer ||
                    FrequencySolver.AdaptiveHistogram(input, least) != answer)
                {
                    throw new InvalidOperationException("Solver variants disagree.");
                }
            }

            if (expected is { } known && known != (part1, part2))
            {
                throw new InvalidOperationException($"Expected {known.Part1}/{known.Part2}; computed {part1}/{part2}.");
            }

            if (output is not null)
            {
                AnswerWriter.Write(args[0], output, part1, part2);
            }

            Console.WriteLine(part1.ToString(CultureInfo.InvariantCulture));
            Console.WriteLine(part2.ToString(CultureInfo.InvariantCulture));
            return 0;
        }
        catch (Exception exception) when (exception is ArgumentException or IOException or FormatException or
                                          OverflowException or InvalidOperationException or UnauthorizedAccessException or
                                          PlatformNotSupportedException)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }
}
