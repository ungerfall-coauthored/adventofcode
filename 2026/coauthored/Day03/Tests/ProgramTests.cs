using Xunit;

namespace Day03.Tests;

public class ProgramTests
{
    // Part 1 counts five axis-aligned squares; Part 2 adds the rotated one through the middle.
    private const string Lattice = "#.#.#\n.....\n#.#.#\n.....\n#.#.#\n";

    [Fact]
    public void PrintsBothAnswersAndAcceptsMatchingExpectations()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Lattice);

        (int exitCode, string output, string error) = Run(input, "--expect", "5", "6");

        Assert.Equal(0, exitCode);
        Assert.Equal($"5{Environment.NewLine}6{Environment.NewLine}", output);
        Assert.Equal(string.Empty, error);
    }

    [Fact]
    public void WritesTheAnswerFileOnlyAfterVerification()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Lattice);
        string answers = Path.Combine(directory.Path, "answers.txt");

        (int mismatchCode, string mismatchOutput, string mismatchError) = Run(input, "--expect", "5", "7", "--output", answers);
        Assert.Equal(1, mismatchCode);
        Assert.Equal(string.Empty, mismatchOutput);
        Assert.Equal($"Expected 5/7; computed 5/6.{Environment.NewLine}", mismatchError);
        Assert.False(File.Exists(answers));

        (int exitCode, _, _) = Run(input, "--output", answers, "--expect", "5", "6");
        Assert.Equal(0, exitCode);
        Assert.Equal("5\n6\n", File.ReadAllText(answers));
        Assert.Equal(Lattice, File.ReadAllText(input));
    }

    [Fact]
    public void RejectsInputUsedAsOutput()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Lattice);

        (int exitCode, _, string error) = Run(input, "--output", input);

        Assert.Equal(1, exitCode);
        Assert.Contains("same file", error, StringComparison.Ordinal);
        Assert.Equal(Lattice, File.ReadAllText(input));
    }

    public static TheoryData<string[]> InvalidOptions => new()
    {
        { [] },
        { ["--bogus"] },
        { ["--output"] },
        { ["--expect", "5"] },
        { ["--expect", "5", "6", "--expect", "5", "6"] },
        { ["--output", "a.txt", "--output", "b.txt"] },
        { ["--expect", "five", "6"] },
    };

    [Theory]
    [MemberData(nameof(InvalidOptions))]
    public void RejectsInvalidArguments(string[] options)
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Lattice);
        string[] arguments = options.Length == 0 ? [] : [input, .. options];

        (int exitCode, string output, string error) = Run(arguments);

        Assert.Equal(1, exitCode);
        Assert.Equal(string.Empty, output);
        Assert.NotEqual(string.Empty, error);
    }

    [Fact]
    public void ReportsMissingAndMalformedInput()
    {
        using TemporaryDirectory directory = new();

        (int missingCode, _, string missingError) = Run(Path.Combine(directory.Path, "missing.txt"));
        Assert.Equal(1, missingCode);
        Assert.NotEqual(string.Empty, missingError);

        string malformed = directory.Write("malformed.txt", "#.\n#x\n");
        (int malformedCode, string output, string malformedError) = Run(malformed);
        Assert.Equal(1, malformedCode);
        Assert.Equal(string.Empty, output);
        Assert.Contains("row 2, column 2", malformedError, StringComparison.Ordinal);
    }

    private static (int ExitCode, string Output, string Error) Run(params string[] arguments)
    {
        using StringWriter output = new();
        using StringWriter error = new();
        int exitCode = Program.Run(arguments, output, error);
        return (exitCode, output.ToString(), error.ToString());
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"day03-program-{Guid.NewGuid():N}");
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public string Write(string name, string contents)
        {
            string path = System.IO.Path.Combine(Path, name);
            File.WriteAllText(path, contents);
            return path;
        }

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
