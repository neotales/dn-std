using System.Text;

namespace Neotales.DotEnv.Tests;

public static class RehomeContractTests
{
    [Fact]
    public static void ParseFailureLeavesCallerStreamOpen()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("KEY=\"value\"suffix"));
        Assert.Throws<DotEnvParseException>(() => DotEnvFile.ParseStream(stream));
        Assert.True(stream.CanRead);
    }

    [Fact]
    public static async Task CancelledReadLeavesCallerStreamOpen()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("KEY=value"));
        using var source = new CancellationTokenSource();
        source.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => DotEnvFile.ParseStreamAsync(stream, source.Token));
        Assert.True(stream.CanRead);
    }

    [Fact]
    public static async Task TryParseFileReturnsCancellationAsError()
    {
        var path = Path.GetTempFileName();
        try
        {
            using var source = new CancellationTokenSource();
            source.Cancel();
            var result = await DotEnvFile.TryParseFileAsync(path, source.Token);
            Assert.False(result.IsOk);
            Assert.IsAssignableFrom<OperationCanceledException>(result.Error);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
