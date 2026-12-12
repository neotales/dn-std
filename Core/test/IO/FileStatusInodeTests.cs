using Neotales.IO.Extras;

namespace Neotales.IO.Tests;

public static class FileStatusInodeTests
{
    [Fact]
    public static void Stat_Reports_A_Non_Zero_Inode_On_Unix()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Unix native file status is unavailable on Windows.");
        var path = Path.GetTempFileName();
        try
        {
            Assert.NotEqual(0, File.Stat(path).Ino);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public static void Two_Different_Files_Have_Different_Inodes()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Unix native file status is unavailable on Windows.");
        var directory = Directory.CreateTempSubdirectory("inode").FullName;
        try
        {
            var first = Path.Combine(directory, "first");
            var second = Path.Combine(directory, "second");
            File.WriteAllText(first, "one");
            File.WriteAllText(second, "two");
            var firstIno = File.Stat(first).Ino;
            var secondIno = File.Stat(second).Ino;
            Assert.NotEqual(0, firstIno);
            Assert.NotEqual(firstIno, secondIno);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public static void The_Device_Id_And_Size_Read_Correctly_Before_The_Gap()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), "Unix native file status is unavailable on Windows.");
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, new string('x', 4096));
            var status = File.Stat(path);
            Assert.NotEqual(0, status.Dev);
            Assert.Equal(4096, status.Size);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
