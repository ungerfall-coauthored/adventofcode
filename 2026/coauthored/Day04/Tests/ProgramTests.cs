using Xunit;

namespace Day04.Tests;

public class ProgramTests
{
    private const string Sample = "rgbrgbrgbr\n";

    [Fact]
    public void VerifiesAndPrintsBothExpectedAnswers()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Sample);
        (int exitCode, string output, string error) = Run(input, "--expect", "3", "3");

        Assert.Equal(0, exitCode);
        Assert.Equal($"3{Environment.NewLine}3{Environment.NewLine}", output);
        Assert.Empty(error);
    }

    [Fact]
    public void WritesAnswersOnlyAfterExpectationChecksPass()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Sample);
        string outputPath = Path.Combine(directory.Path, "answers.txt");

        (int mismatchCode, _, string mismatchError) = Run(input, "--expect", "3", "4", "--output", outputPath);
        Assert.Equal(1, mismatchCode);
        Assert.Contains("Expected 3/4; computed 3/3.", mismatchError, StringComparison.Ordinal);
        Assert.False(File.Exists(outputPath));

        (int successCode, _, _) = Run(input, "--output", outputPath, "--expect", "3", "3");
        Assert.Equal(0, successCode);
        Assert.Equal("3\n3\n", File.ReadAllText(outputPath));
        Assert.Equal(Sample, File.ReadAllText(input));
    }

    [Fact]
    public void RejectsInputAsOutput()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Sample);
        (int exitCode, _, string error) = Run(input, "--output", input);

        Assert.Equal(1, exitCode);
        Assert.Contains("same file", error, StringComparison.Ordinal);
        Assert.Equal(Sample, File.ReadAllText(input));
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
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"day04-tests-{Guid.NewGuid():N}");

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
