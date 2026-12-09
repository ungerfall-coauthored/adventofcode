using System.Runtime.InteropServices;
using Xunit;

namespace Day06.Tests;

public class CommandTests
{
    private const string Example = "7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3";

    private static readonly string[] ExampleArguments =
        ["--anchor", "1=11,20", "--anchor", "2=10,22", "--anchor", "3=12,20", "--find", "7"];

    [Fact]
    public void PrintsBothAnswersAndAcceptsMatchingExpectations()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);

        (int code, string output, string error) = Run([input, .. ExampleArguments, "--expect", "6", "12,22"]);

        Assert.Equal(0, code);
        Assert.Equal($"6{Environment.NewLine}12,22{Environment.NewLine}", output);
        Assert.Empty(error);
    }

    [Fact]
    public void WritesAnswersOnlyAfterTheChecksPass()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string answers = Path.Combine(directory.Path, "answers.txt");

        (int failedCode, string failedOutput, string failedError) =
            Run([input, .. ExampleArguments, "--expect", "6", "12,23", "--output", answers]);
        Assert.Equal(1, failedCode);
        Assert.Empty(failedOutput);
        Assert.Contains("Expected", failedError, StringComparison.Ordinal);
        Assert.False(File.Exists(answers));

        (int successCode, _, _) = Run([input, .. ExampleArguments, "--expect", "6", "12,22", "--output", answers]);
        Assert.Equal(0, successCode);
        Assert.Equal("6\n12,22\n", File.ReadAllText(answers));
        Assert.Equal(Example, File.ReadAllText(input));
    }

    [Fact]
    public void RejectsOutputAliasesOfTheInput()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string symbolic = Path.Combine(directory.Path, "symbolic.txt");
        string dangling = Path.Combine(directory.Path, "dangling.txt");
        File.CreateSymbolicLink(symbolic, input);
        File.CreateSymbolicLink(dangling, Path.Combine(directory.Path, "missing.txt"));

        (int sameCode, _, string sameError) = Run([input, .. ExampleArguments, "--output", input]);
        Assert.Equal(1, sameCode);
        Assert.Contains("same file", sameError, StringComparison.Ordinal);

        Assert.Equal(1, Run([input, .. ExampleArguments, "--output", symbolic]).ExitCode);
        Assert.Equal(1, Run([input, .. ExampleArguments, "--output", dangling]).ExitCode);
        Assert.Equal(Example, File.ReadAllText(input));
        Assert.NotNull(new FileInfo(dangling).LinkTarget);

        if (OperatingSystem.IsLinux())
        {
            string hard = Path.Combine(directory.Path, "hard.txt");
            Assert.Equal(0, CreateHardLink(input, hard));
            Assert.Equal(1, Run([input, .. ExampleArguments, "--output", hard]).ExitCode);
            Assert.Equal(Example, File.ReadAllText(input));
        }
    }

    [Fact]
    public void RejectsSymbolicLinkDestinationsThatPointElsewhere()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string target = directory.Write("target.txt", "keep\n");
        string link = Path.Combine(directory.Path, "link.txt");
        File.CreateSymbolicLink(link, target);

        (int code, string output, string error) = Run([input, .. ExampleArguments, "--output", link]);

        Assert.Equal(1, code);
        Assert.Empty(output);
        Assert.Contains("symbolic link", error, StringComparison.Ordinal);
        Assert.Equal("keep\n", File.ReadAllText(target));
        Assert.Equal(target, new FileInfo(link).LinkTarget);
    }

    [Fact]
    public void RejectsUsageErrors()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string[][] invalid =
        [
            [],
            [input],
            [input, "--find", "7"],
            [input, "--anchor", "1=11,20", "--anchor", "2=10,22"],
            [input, .. ExampleArguments, "--find", "7"],
            [input, .. ExampleArguments, "--verbose"],
            [input, .. ExampleArguments, "--expect", "6"],
            [input, .. ExampleArguments, "--expect", "x", "12,22"],
            [input, .. ExampleArguments, "--output"],
            [input, .. ExampleArguments, "--output", "a.txt", "--output", "b.txt"],
            [input, "--anchor", "1=2", "--find", "7"],
            [input, "--anchor", "1=11,20", "--anchor", "1=11,20", "--find", "7"],
            [input, "--anchor", "1=11,20", "--anchor", "2=10,22", "--anchor", "3=12,20", "--find", "x"],
            [input, "--anchor", "1=11,20", "--anchor", "2=10,22", "--anchor", "3=12,20", "--find", "99"],
        ];

        foreach (string[] arguments in invalid)
        {
            (int code, string output, string error) = Run(arguments);
            Assert.True(code == 1, $"Expected a usage failure for: {string.Join(' ', arguments)}");
            Assert.Empty(output);
            Assert.NotEmpty(error);
        }
    }

    [Fact]
    public void ReportsMissingMalformedAndNonGridInputs()
    {
        using TemporaryDirectory directory = new();
        string malformed = directory.Write("malformed.txt", "1-2,");
        string notAGrid = directory.Write("path.txt", "1-2\n2-3");
        const string lookalike = "1-2\n2-3\n3-4\n4-1\n5-7,8,9\n6-7,8,9\n7-9\n8-9";
        string disconnected = directory.Write("disconnected.txt", lookalike);
        string[] arguments = ["--anchor", "1=0,0", "--anchor", "2=1,0", "--anchor", "5=0,5", "--find", "9"];

        Assert.Equal(1, Run([Path.Combine(directory.Path, "missing.txt"), .. arguments]).ExitCode);
        Assert.Equal(1, Run([malformed, .. arguments]).ExitCode);
        Assert.Equal(1, Run([notAGrid, .. arguments]).ExitCode);
        Assert.Equal(1, Run([disconnected, .. arguments]).ExitCode);

        // This rewired grid keeps a grid's degree profile. The breadth-first part 2 variants answer with a wrong
        // position, but the corner-distances and row-sweep variants reject it, so the executable fails.
        string rewired = directory.Write("rewired.txt", GridFixture.RewiredFiveByFive());
        Assert.Equal(1, Run([rewired, "--anchor", "1=0,0", "--anchor", "2=1,0", "--anchor", "6=0,1", "--find", "25"]).ExitCode);
    }

    [Fact]
    public void RejectsANonGridThatOnlyTheRowSweepDetects()
    {
        // Rewiring wires 2-3 and 7-8 of the row-by-row 3x3 grid (1 2 3 / 4 5 6 / 7 8 9) into 2-8 and 7-3 keeps the
        // degree profile and connectivity of a grid; the other variants accept it and only the row sweep notices.
        const string rewired = "1-2,4\n2-5,8\n3-6\n4-5,7\n5-6,8\n6-9\n7-3\n8-9";
        Anchor[] anchors = [new(1, new(0, 0)), new(2, new(1, 0)), new(4, new(0, 1))];
        Variants.AssertPart1(5, rewired);
        Assert.Equal(
            LightGridSolver.Part2HashBfs(rewired, anchors, 9),
            LightGridSolver.Part2CornerBfs(rewired, anchors, 9));
        Assert.Throws<InvalidOperationException>(() => LightGridSolver.Part2RowSweep(rewired, anchors, 9));

        using TemporaryDirectory directory = new();
        string input = directory.Write("rewired.txt", rewired);

        (int code, string output, string error) =
            Run([input, "--anchor", "1=0,0", "--anchor", "2=1,0", "--anchor", "4=0,1", "--find", "9"]);

        Assert.Equal(1, code);
        Assert.Empty(output);
        Assert.Contains("square grid", error, StringComparison.Ordinal);
    }

    [Fact]
    public void WritesTwoLinesAndPreservesTheInput()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string answers = directory.Write("answers.txt", "old\n");

        AnswerWriter.Write(input, answers, 6, new Point(-12, 22));

        Assert.Equal("6\n-12,22\n", File.ReadAllText(answers));
        Assert.Equal(Example, File.ReadAllText(input));
        Assert.Equal(new[] { "answers.txt", "input.txt" }, new DirectoryInfo(directory.Path).GetFiles().Select(file => file.Name).Order());
    }

    [Fact]
    public void RemovesTheTemporaryFileWhenTheDestinationCannotBeReplaced()
    {
        using TemporaryDirectory directory = new();
        string input = directory.Write("input.txt", Example);
        string answers = Path.Combine(directory.Path, "answers");
        Directory.CreateDirectory(answers);

        Assert.ThrowsAny<IOException>(() => AnswerWriter.Write(input, answers, 6, new Point(12, 22)));

        Assert.Equal(new[] { "input.txt" }, new DirectoryInfo(directory.Path).GetFiles().Select(file => file.Name));
        Assert.Empty(Directory.GetFileSystemEntries(answers));
    }

    private static (int ExitCode, string Output, string Error) Run(string[] args)
    {
        using StringWriter output = new();
        using StringWriter error = new();
        int code = Program.Run(args, output, error);
        return (code, output.ToString(), error.ToString());
    }

    [DllImport("libc", EntryPoint = "link", SetLastError = true)]
    private static extern int CreateHardLink(string existingPath, string newPath);

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"day06-tests-{Guid.NewGuid():N}");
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
