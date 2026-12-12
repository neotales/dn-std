using Neotales.Exec;

namespace Neotales.Tests;

public static class RehomeContractTests
{
    [Fact]
    public static void ArgumentConstructorCopiesInputWithoutSplitting()
    {
        string[] input = ["command", "two words", "literal;$HOME", ""];
        var args = new CommandArgs(input);
        input[1] = "changed";
        Assert.Equal(new[] { "command", "two words", "literal;$HOME", "" }, args);
    }
}
