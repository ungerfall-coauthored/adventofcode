using System.Runtime.InteropServices;
using Xunit;

namespace Day02.Tests;

public class AnswerWriterTests
{
    [Fact]
    public void WritesTwoAnswersAndPreservesInput()
    {
        string directory = CreateTemporaryDirectory();
        try
        {
            string input = Path.Combine(directory, "input.txt");
            string output = Path.Combine(directory, "answers.txt");
            File.WriteAllText(input, "roygbv");

            AnswerWriter.Write(input, output, 11, 35);

            Assert.Equal("roygbv", File.ReadAllText(input));
            Assert.Equal("11\n35\n", File.ReadAllText(output));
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
            File.WriteAllText(input, "roygbv");

            Assert.Throws<IOException>(() => AnswerWriter.Write(input, input, 11, 35));
            Assert.Equal("roygbv", File.ReadAllText(input));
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
            File.WriteAllText(input, "roygbv");
            Assert.Equal(0, CreateHardLink(input, alias));

            Assert.Throws<IOException>(() => AnswerWriter.Write(input, alias, 11, 35));
            Assert.Equal("roygbv", File.ReadAllText(input));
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
            File.WriteAllText(input, "roygbv");
            File.WriteAllText(target, "keep");
            File.CreateSymbolicLink(link, target);

            Assert.Throws<IOException>(() => AnswerWriter.Write(input, link, 11, 35));
            Assert.Equal("keep", File.ReadAllText(target));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static string CreateTemporaryDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"day02-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(directory);
        return directory;
    }

    [DllImport("libc", EntryPoint = "link", SetLastError = true)]
    private static extern int CreateHardLink(string existingPath, string newPath);
}
