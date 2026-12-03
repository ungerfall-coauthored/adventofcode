using System.Runtime.InteropServices;
using Xunit;

namespace Day03.Tests;

public class AnswerWriterTests
{
    private const string Map = "#.\n.#\n";

    [Fact]
    public void WritesTwoAnswersAndPreservesInput()
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            string output = Path.Combine(directory, "answers.txt");
            File.WriteAllText(input, Map);

            AnswerWriter.Write(input, output, 11, 35);

            Assert.Equal(Map, File.ReadAllText(input));
            Assert.Equal("11\n35\n", File.ReadAllText(output));
            Assert.Equal(new[] { "answers.txt", "input.txt" }, new DirectoryInfo(directory).GetFiles().Select(file => file.Name).Order().ToArray());
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void ReplacesAnExistingOutputFile()
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            string output = Path.Combine(directory, "answers.txt");
            File.WriteAllText(input, Map);
            File.WriteAllText(output, "old\n");

            AnswerWriter.Write(input, output, 1, 2);

            Assert.Equal("1\n2\n", File.ReadAllText(output));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void RejectsInputAsOutput()
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            File.WriteAllText(input, Map);

            Assert.Throws<IOException>(() => AnswerWriter.Write(input, input, 1, 2));
            Assert.Equal(Map, File.ReadAllText(input));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void RejectsHardLinkOutputToInput()
    {
        if (!OperatingSystem.IsLinux())
        {
            return;
        }

        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            string alias = Path.Combine(directory, "alias.txt");
            File.WriteAllText(input, Map);
            Assert.Equal(0, CreateHardLink(input, alias));

            Assert.Throws<IOException>(() => AnswerWriter.Write(input, alias, 1, 2));
            Assert.Equal(Map, File.ReadAllText(input));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void RejectsSymbolicLinkDestination()
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            string target = Path.Combine(directory, "target.txt");
            string link = Path.Combine(directory, "link.txt");
            File.WriteAllText(input, Map);
            File.WriteAllText(target, "keep");
            File.CreateSymbolicLink(link, target);

            Assert.Throws<IOException>(() => AnswerWriter.Write(input, link, 1, 2));
            Assert.Equal("keep", File.ReadAllText(target));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void RemovesTheTemporaryFileWhenTheDestinationCannotBeReplaced()
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            string output = Path.Combine(directory, "answers");
            File.WriteAllText(input, Map);
            Directory.CreateDirectory(output);

            Assert.ThrowsAny<IOException>(() => AnswerWriter.Write(input, output, 1, 2));

            Assert.Equal(new[] { "input.txt" }, new DirectoryInfo(directory).GetFiles().Select(file => file.Name).ToArray());
            Assert.Empty(Directory.GetFileSystemEntries(output));
            Assert.Equal(Map, File.ReadAllText(input));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"day03-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }

    [DllImport("libc", EntryPoint = "link", SetLastError = true)]
    private static extern int CreateHardLink(string existingPath, string newPath);
}
