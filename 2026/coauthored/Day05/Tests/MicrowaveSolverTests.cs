using Xunit;
using System.Numerics;

namespace Day05.Tests;

public class MicrowaveSolverTests
{
    private const string Example = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    [Fact]
    public void Part1MatchesTheOfficialExample()
    {
        Assert.Equal(4_268, MicrowaveSolver.Part1HashSet(Example));
        Assert.Equal(4_268, MicrowaveSolver.Part1Queue(Example));
    }

    [Fact]
    public void Part2MatchesTheOfficialExample()
    {
        Assert.Equal(35_332_647, MicrowaveSolver.Part2DenseQueue(Example));
        Assert.Equal(35_332_647, MicrowaveSolver.Part2BitsetFrontier(Example));
    }

    [Fact]
    public void Part1VariantsMatchASequenceEnumerationOracle()
    {
        Random random = new(20261205);
        string[] available = ["[0]", "[7]", "[*2]", "[/3]", "[2->9]", "[oct]", "[bksp]"];
        for (int trial = 0; trial < 100; trial++)
        {
            string input = string.Join(' ', Enumerable.Range(0, random.Next(1, 7))
                .Select(_ => available[random.Next(available.Length)]));
            long expected = OracleAtMostThree(input);

            Assert.Equal(expected, MicrowaveSolver.Part1HashSet(input));
            Assert.Equal(expected, MicrowaveSolver.Part1Queue(input));
        }
    }

    [Fact]
    public void Part2VariantsMatchAQueueOracleOnSeededInputs()
    {
        Random random = new(20261206);
        string[] available = ["[0]", "[3]", "[*2]", "[/3]", "[1->8]", "[oct]", "[bksp]"];
        for (int trial = 0; trial < 15; trial++)
        {
            string input = string.Join(' ', Enumerable.Range(0, random.Next(1, 5))
                .Select(_ => available[random.Next(available.Length)]));
            long expected = OracleAllReachable(input);

            Assert.Equal(expected, MicrowaveSolver.Part2DenseQueue(input));
            Assert.Equal(expected, MicrowaveSolver.Part2BitsetFrontier(input));
        }
    }

    [Theory]
    [InlineData("[9] [*2]")]
    [InlineData("[9]\r\n[/2]\r\n")]
    [InlineData("[9]   [*2]   ")]
    public void AcceptsWhitespaceSeparatedButtons(string input)
    {
        Assert.Equal(
            MicrowaveSolver.Part1Queue(input),
            MicrowaveSolver.Part1HashSet(input));
        Assert.Equal(
            MicrowaveSolver.Part2DenseQueue(input),
            MicrowaveSolver.Part2BitsetFrontier(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("[9] [/?]")]
    [InlineData("[/0]")]
    [InlineData("[->2]")]
    [InlineData("[1->]")]
    [InlineData("[1->x]")]
    [InlineData("[9")]
    public void RejectsMalformedButtons(string input)
    {
        Assert.Throws<FormatException>(() => MicrowaveSolver.Part1Queue(input));
        Assert.Throws<FormatException>(() => MicrowaveSolver.Part2BitsetFrontier(input));
    }

    [Fact]
    public void HonorsScreenLimitAndButtonSemantics()
    {
        Assert.Equal(9_999, MicrowaveSolver.Part2DenseQueue("[9999] [*2]"));
        Assert.Equal(9_999, MicrowaveSolver.Part2BitsetFrontier("[9999] [*2]"));
        Assert.Equal(0, MicrowaveSolver.Part2DenseQueue("[0] [bksp]"));
        string input = "[9999] [oct] [/2] [bksp] [9->0] [0->1] [*12345678901234567890]";
        Assert.Equal(OracleAllReachable("[9999] [oct] [/2] [bksp] [9->0] [0->1] [*10000]"),
            MicrowaveSolver.Part2DenseQueue(input));
        Assert.Equal(MicrowaveSolver.Part2DenseQueue(input), MicrowaveSolver.Part2BitsetFrontier(input));
    }

    [Fact]
    public void Part1HasNoDisplayLimitAndSupportsLargeValues()
    {
        BigInteger value = BigInteger.Parse("12345678901234567890");
        BigInteger appended = BigInteger.Parse("1234567890123456789012345678901234567890");
        BigInteger thrice = BigInteger.Parse("123456789012345678901234567890123456789012345678901234567890");
        BigInteger expected = value + appended + thrice;
        Assert.Equal(expected, MicrowaveSolver.Part1HashSet("[12345678901234567890]"));
        Assert.Equal(expected, MicrowaveSolver.Part1Queue("[12345678901234567890]"));
        Assert.Equal(0, MicrowaveSolver.Part2DenseQueue("[12345678901234567890]"));
    }

    [Fact]
    public void AppendPreservesLeadingZeroes()
    {
        Assert.Equal(OracleAtMostThree("[1] [01]"), MicrowaveSolver.Part1HashSet("[1] [01]"));
        Assert.Equal(OracleAtMostThree("[1] [01]"), MicrowaveSolver.Part1Queue("[1] [01]"));
        Assert.Equal(OracleAllReachable("[1] [01]"), MicrowaveSolver.Part2DenseQueue("[1] [01]"));
        Assert.Equal(OracleAllReachable("[1] [01]"), MicrowaveSolver.Part2BitsetFrontier("[1] [01]"));
    }

    [Theory]
    [InlineData("[10] [10->2] [2->123]")]
    [InlineData("[1] [1->10000]")]
    [InlineData("[1] [1->01]")]
    public void ReplacesNumberSequencesAndAppliesPart2Limit(string input)
    {
        Assert.Equal(OracleAtMostThree(input), MicrowaveSolver.Part1HashSet(input));
        Assert.Equal(OracleAtMostThree(input), MicrowaveSolver.Part1Queue(input));
        Assert.Equal(OracleAllReachable(input), MicrowaveSolver.Part2DenseQueue(input));
        Assert.Equal(OracleAllReachable(input), MicrowaveSolver.Part2BitsetFrontier(input));
    }

    [Fact]
    public void UnboundedOctalAndArithmeticCanExceedTheDisplayLimit()
    {
        Assert.Equal(OracleAtMostThree("[9] [oct] [*9999] [/3] [bksp] [9->0]"),
            MicrowaveSolver.Part1HashSet("[9] [oct] [*9999] [/3] [bksp] [9->0]"));
        Assert.Equal(OracleAtMostThree("[9] [oct] [*9999] [/3] [bksp] [9->0]"),
            MicrowaveSolver.Part1Queue("[9] [oct] [*9999] [/3] [bksp] [9->0]"));
    }

    [Fact]
    public void WritesAnswersOnlyAfterChecksAndRejectsInputOutputAliases()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string outputPath = Path.Combine(directory.Path, "answers.txt");
        (int failedCode, _, string failedError) = Run(input, "--expect", "1", "2", "--output", outputPath);
        Assert.Equal(1, failedCode);
        Assert.Contains("Expected", failedError, StringComparison.Ordinal);
        Assert.False(File.Exists(outputPath));

        (int successCode, _, _) = Run(input, "--expect", "4268", "35332647", "--output", outputPath);
        Assert.Equal(0, successCode);
        Assert.Equal("4268\n35332647\n", File.ReadAllText(outputPath));
        Assert.Equal(Example, File.ReadAllText(input));

        (int aliasCode, _, string aliasError) = Run(input, "--output", input);
        Assert.Equal(1, aliasCode);
        Assert.Contains("same file", aliasError, StringComparison.Ordinal);
        Assert.Equal(Example, File.ReadAllText(input));
    }

    [Fact]
    public void RejectsSymlinkDestinationsAndInputAliases()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string alias = Path.Combine(directory.Path, "alias.txt");
        File.CreateSymbolicLink(alias, input);
        Assert.Equal(1, Run(input, "--output", alias).ExitCode);
        Assert.Equal(Example, File.ReadAllText(input));

        string dangling = Path.Combine(directory.Path, "dangling.txt");
        File.CreateSymbolicLink(dangling, Path.Combine(directory.Path, "missing.txt"));
        Assert.Equal(1, Run(input, "--output", dangling).ExitCode);
        Assert.NotNull(new FileInfo(dangling).LinkTarget);
    }

    [Fact]
    public void WritesAndChecksPart1BeyondInt64()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", "[12345678901234567890]");
        string outputPath = Path.Combine(directory.Path, "answers.txt");
        string expected = (BigInteger.Parse("12345678901234567890") +
            BigInteger.Parse("1234567890123456789012345678901234567890") +
            BigInteger.Parse("123456789012345678901234567890123456789012345678901234567890")).ToString();
        Assert.Equal(0, Run(input, "--expect", expected, "0", "--output", outputPath).ExitCode);
        Assert.Equal($"{expected}\n0\n", File.ReadAllText(outputPath));
    }

    private static long OracleAtMostThree(string input)
    {
        string[] buttons = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        HashSet<int> values = [0];
        HashSet<int> frontier = [0];
        for (int press = 0; press < 3; press++)
        {
            HashSet<int> next = [];
            foreach (int state in frontier)
            {
                foreach (string button in buttons)
                {
                    next.Add(OracleApply(button, state));
                }
            }

            values.UnionWith(next);
            frontier = next;
        }

        return values.Sum(value => (long)value);
    }

    private static long OracleAllReachable(string input)
    {
        string[] buttons = input.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        HashSet<int> visited = [0];
        Queue<int> queue = new();
        queue.Enqueue(0);
        while (queue.TryDequeue(out int state))
        {
            foreach (string button in buttons)
            {
                int next = OracleApply(button, state, capped: true);
                if (visited.Add(next))
                {
                    queue.Enqueue(next);
                }
            }
        }

        return visited.Sum(value => (long)value);
    }

    private static int OracleApply(string token, int state, bool capped = false)
    {
        string label = token[1..^1];
        if (label == "oct")
        {
            string octal = Convert.ToString(state, 8);
            int result = int.Parse(octal, System.Globalization.CultureInfo.InvariantCulture);
            return capped && result > 9_999 ? state : result;
        }

        if (label == "bksp")
        {
            return state / 10;
        }

        if (label.StartsWith('*'))
        {
            long result = (long)state * int.Parse(label[1..], System.Globalization.CultureInfo.InvariantCulture);
            return capped && result > 9_999 ? state : (int)result;
        }

        if (label.StartsWith('/'))
        {
            return state / int.Parse(label[1..], System.Globalization.CultureInfo.InvariantCulture);
        }

        int arrow = label.IndexOf("->", StringComparison.Ordinal);
        if (arrow >= 0)
        {
            string digits = state.ToString(System.Globalization.CultureInfo.InvariantCulture)
                .Replace(label[..arrow], label[(arrow + 2)..], StringComparison.Ordinal);
            BigInteger result = BigInteger.Parse(digits, System.Globalization.CultureInfo.InvariantCulture);
            return capped && result > 9_999 ? state : (int)result;
        }

        int appended = int.Parse(label, System.Globalization.CultureInfo.InvariantCulture);
        long extended = state == 0 ? appended : (state * (long)Math.Pow(10, label.Length)) + appended;
        return capped && extended > 9_999 ? state : (int)extended;
    }

    private static (int ExitCode, string Output, string Error) Run(params string[] args)
    {
        using StringWriter output = new();
        using StringWriter error = new();
        int code = Program.Run(args, output, error);
        return (code, output.ToString(), error.ToString());
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory() =>
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"day05-tests-{Guid.NewGuid():N}");

        public string Path { get; } = null!;

        public string Write(string name, string contents)
        {
            Directory.CreateDirectory(Path);
            string path = System.IO.Path.Combine(Path, name);
            File.WriteAllText(path, contents);
            return path;
        }

        public void Dispose()
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
    }
}
