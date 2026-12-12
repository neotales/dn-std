namespace Neotales.Colors.Primitives.Tests;

public static class RehomeContractTests
{
    [Fact]
    public static void DisplayP3ClampsFiniteComponents()
    {
        var color = new DisplayP3(-1, 0.5, 2);
        Assert.Equal(0, color.R);
        Assert.Equal(0.5, color.G);
        Assert.Equal(1, color.B);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.PositiveInfinity)]
    public static void AlphaRejectsOutsideRange(double value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Alpha(value));
    }

    [Fact]
    public static void AlphaCurrentlyPreservesNaN()
    {
        Assert.True(double.IsNaN(new Alpha(double.NaN).A));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(255, 255, 255)]
    [InlineData(255, 0, 0)]
    public static void HslRoundTripsBoundaryColors(byte r, byte g, byte b)
    {
        var rgb = new Rgb(r, g, b);
        Assert.Equal(rgb, rgb.ToHsl().ToRgb());
    }
}
