using System.Globalization;
using System.Runtime.InteropServices;

namespace Day01;

public static class AnswerWriter
{
    public static void Write(string inputPath, string outputPath, long part1, long part2)
    {
        string input = Path.GetFullPath(inputPath);
        string output = Path.GetFullPath(outputPath);
        if (input == output || SameFile(input, output))
        {
            throw new IOException("Input and output must not refer to the same file.");
        }

        if (new FileInfo(output).LinkTarget is not null)
        {
            throw new IOException("The output destination must not be a symbolic link.");
        }

        string temporary = Path.Combine(Path.GetDirectoryName(output)!, $".day01-{Guid.NewGuid():N}.tmp");
        try
        {
            using (FileStream stream = new(temporary, FileMode.CreateNew, FileAccess.Write))
            using (StreamWriter writer = new(stream))
            {
                writer.Write(part1.ToString(CultureInfo.InvariantCulture));
                writer.Write('\n');
                writer.Write(part2.ToString(CultureInfo.InvariantCulture));
                writer.Write('\n');
            }

            File.Move(temporary, output, overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private static bool SameFile(string input, string output)
    {
        if (!File.Exists(output))
        {
            return false;
        }

        if (!OperatingSystem.IsLinux())
        {
            throw new PlatformNotSupportedException("Replacing an existing answer file requires Linux file-identity checks.");
        }

        if (Statx(-100, input, 0, 0x7ff, out FileIdentity left) != 0 ||
            Statx(-100, output, 0, 0x7ff, out FileIdentity right) != 0 ||
            (left.Mask & right.Mask & 0x100) == 0)
        {
            throw new IOException("Cannot verify input/output file identities.");
        }

        return left.Inode == right.Inode && left.DeviceMajor == right.DeviceMajor && left.DeviceMinor == right.DeviceMinor;
    }

    [DllImport("libc", EntryPoint = "statx", SetLastError = true)]
    private static extern int Statx(int directory, string path, int flags, uint mask, out FileIdentity identity);

    [StructLayout(LayoutKind.Explicit, Size = 256)]
    private struct FileIdentity
    {
        // Linux statx has a fixed 256-byte ABI, including these identity fields.
        [FieldOffset(0)] public uint Mask;
        [FieldOffset(32)] public ulong Inode;
        [FieldOffset(136)] public uint DeviceMajor;
        [FieldOffset(140)] public uint DeviceMinor;
    }
}
