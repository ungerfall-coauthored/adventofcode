using System.Runtime.InteropServices;
using Xunit;

namespace Day01.Tests;

public sealed class CommandTests : IDisposable
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), $"aoc-day01-{Guid.NewGuid():N}");

    public CommandTests() => Directory.CreateDirectory(directory);

    [Fact]
    public void ExpectedAnswersDoNotRequireOutputPath()
    {
        string input = Input();
        Assert.Equal(0, Program.Main([input, "--expect", "30", "30"]));
        Assert.Single(Directory.GetFiles(directory));
    }

    [Fact]
    public void WritesExactTwoLineOutputAndReplacesExistingFile()
    {
        string input = Input();
        string output = Path.Combine(directory, "answers.txt");
        File.WriteAllText(output, "previous output");
        Assert.Equal(0, Program.Main([input, "--output", output]));
        Assert.Equal("30\n30\n", File.ReadAllText(output));
        Assert.Equal("2\n3\n5\n", File.ReadAllText(input));
        Assert.Equal(2, Directory.GetFiles(directory).Length);
    }

    [Fact]
    public void WrongExpectedAnswerPreservesOutput()
    {
        string input = Input();
        string output = Path.Combine(directory, "answers.txt");
        File.WriteAllText(output, "previous output");
        Assert.Equal(1, Program.Main([input, "--expect", "31", "30", "--output", output]));
        Assert.Equal("previous output", File.ReadAllText(output));
    }

    [Fact]
    public void RejectsInputAsOutput()
    {
        string input = Input();
        Assert.Throws<IOException>(() => AnswerWriter.Write(input, input, 30, 30));
        Assert.Equal("2\n3\n5\n", File.ReadAllText(input));
    }

    [Fact]
    public void RejectsSymlinkAndHardlinkAliases()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        string input = Input();
        string symbolic = Path.Combine(directory, "symbolic");
        string hard = Path.Combine(directory, "hard");
        File.CreateSymbolicLink(symbolic, input);
        Assert.Equal(0, Link(input, hard));
        Assert.Throws<IOException>(() => AnswerWriter.Write(input, symbolic, 30, 30));
        Assert.Throws<IOException>(() => AnswerWriter.Write(input, hard, 30, 30));
        Assert.Equal("2\n3\n5\n", File.ReadAllText(input));
    }

    [Fact]
    public void MissingDestinationDirectoryDoesNotModifyInput()
    {
        string input = Input();
        Assert.Throws<DirectoryNotFoundException>(() =>
            AnswerWriter.Write(input, Path.Combine(directory, "missing", "answers"), 30, 30));
        Assert.Equal("2\n3\n5\n", File.ReadAllText(input));
    }

    private string Input()
    {
        string input = Path.Combine(directory, "input.txt");
        File.WriteAllText(input, "2\n3\n5\n");
        return input;
    }

    public void Dispose()
    {
        foreach (string file in Directory.GetFiles(directory))
        {
            File.Delete(file);
        }

        Directory.Delete(directory);
    }

    [DllImport("libc", EntryPoint = "link", SetLastError = true)]
    private static extern int Link(string existing, string newPath);
}
