using Neotales.Secrets.Darwin;

namespace Neotales.Secrets.Tests;

public static class DarwinStatusTests
{
    [Fact]
    public static void ServiceTagMatchesAppleHeader()
    {
        Assert.Equal(0x73766365u, DarwinStatus.ServiceTag);
    }

    [Theory]
    [InlineData(-25300, true)]
    [InlineData(-25303, false)]
    [InlineData(-25293, false)]
    [InlineData(-50, false)]
    [InlineData(0, false)]
    public static void OnlyItemNotFoundMeansMissing(int status, bool expected)
    {
        Assert.Equal(expected, DarwinStatus.IsNotFound(status));
    }
}
