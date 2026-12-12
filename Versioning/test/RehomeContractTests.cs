namespace Neotales.Versioning.Tests;

public static class RehomeContractTests
{
    [Theory]
    [InlineData("2147483647.0.0", true)]
    [InlineData("0.2147483647.2147483647", true)]
    [InlineData("2147483648.0.0", false)]
    [InlineData("0.2147483648.0", false)]
    [InlineData("0.0.2147483648", false)]
    public static void ComponentBounds(string text, bool expected)
    {
        Assert.Equal(expected, SemanticVersion.TryParse(text, out _));
    }

    [Fact]
    public static void ComparisonIsAntisymmetricAndIgnoresBuildMetadata()
    {
        var low = SemanticVersion.Parse("1.2.3-rc.2+one");
        var high = SemanticVersion.Parse("1.2.3-rc.11+two");
        Assert.True(low.CompareTo(high) < 0);
        Assert.True(high.CompareTo(low) > 0);
        Assert.Equal(0, low.CompareTo(SemanticVersion.Parse("1.2.3-rc.2+other")));
    }
}
