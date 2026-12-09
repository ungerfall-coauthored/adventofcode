using System.Globalization;

namespace Day06;

public static class Program
{
    private const string Usage =
        "Usage: Solver INPUT --anchor ID=X,Y --anchor ID=X,Y --anchor ID=X,Y --find ID [--expect PART1 X,Y] [--output OUTPUT]";

    public static int Main(string[] args) => Run(args, Console.Out, Console.Error);

    public static int Run(string[] args, TextWriter output, TextWriter error)
    {
        try
        {
            if (args.Length == 0)
            {
                throw new ArgumentException(Usage);
            }

            string? outputPath = null;
            (int Part1, Point Part2)? expected = null;
            int? lightId = null;
            List<Anchor> anchorList = [];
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
                        int.Parse(args[index + 1], CultureInfo.InvariantCulture),
                        Point.Parse(args[index + 2]));
                    index += 3;
                }
                else if (args[index] == "--anchor" && index + 1 < args.Length)
                {
                    anchorList.Add(Anchor.Parse(args[index + 1]));
                    index += 2;
                }
                else if (args[index] == "--find" && index + 1 < args.Length && lightId is null)
                {
                    lightId = int.Parse(args[index + 1], NumberStyles.None, CultureInfo.InvariantCulture);
                    index += 2;
                }
                else
                {
                    throw new ArgumentException("Invalid or duplicate option.");
                }
            }

            if (lightId is not { } find || anchorList.Count == 0)
            {
                throw new ArgumentException($"Part 2 needs anchors and a light to find. {Usage}");
            }

            Anchor[] anchors = [.. anchorList];
            string input = File.ReadAllText(args[0]);
            LightGraph graph = LightGraph.Parse(input);
            HashGraph hashGraph = HashGraph.Parse(input);

            int part1 = LightGridSolver.Part1BoundaryBfs(graph);
            Point part2 = LightGridSolver.Part2CornerBfs(graph, anchors, find);
            if (LightGridSolver.Part1CornerDistances(graph) != part1 ||
                LightGridSolver.Part1HashLayers(hashGraph) != part1 ||
                LightGridSolver.Part2RowSweep(graph, anchors, find) != part2 ||
                LightGridSolver.Part2HashBfs(hashGraph, anchors, find) != part2)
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
            output.WriteLine(part2.ToString());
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
