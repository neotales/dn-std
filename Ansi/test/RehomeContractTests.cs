namespace Neotales.Tests;

[Collection("AnsiSettings")]
public sealed class RehomeContractTests : IDisposable
{
    private readonly AnsiSettings original = AnsiSettings.Current;

    [Theory]
    [InlineData("")]
    [InlineData("plain\nsecond line")]
    public void NoneModeAddsNoEscapeSequences(string input)
    {
        AnsiSettings.Current = new AnsiSettings { Mode = AnsiMode.None };
        Assert.Equal(input, Ansi.Apply(input, Ansi.Red, Ansi.Bold, Ansi.Underline));
    }

    public void Dispose()
    {
        AnsiSettings.Current = this.original;
    }
}
