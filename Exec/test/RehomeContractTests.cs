using System.Diagnostics;
using System.Text;

namespace Neotales.Exec.Tests;

public static class RehomeContractTests
{
    [Fact]
    public static void DirectArgumentListPreservesSpacesAndMetacharacters()
    {
        Assert.SkipUnless(OperatingSystem.IsLinux(), "This controlled printf executable test requires Linux.");
        var start = new ProcessStartInfo("printf") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        start.ArgumentList.Add("<%s>");
        start.ArgumentList.Add("two words;$(not-a-command)");
        using var process = new ChildProcess(start);
        var output = process.WaitForOutput();
        Assert.Equal(0, output.ExitCode);
        Assert.Equal("<two words;$(not-a-command)>", Encoding.UTF8.GetString(output.Stdout));
        Assert.Empty(output.Stderr);
    }
}

public static class CommandOptionContractTests
{
    private static readonly string[] ExpectedArguments = ["two words", "", "literal;$(not-a-command)"];

    [Fact]
    public static void StartInfoRetainsArgumentBoundariesAndRedirectsAllStreams()
    {
        var command = new Command().WithExecutable("dotnet")
            .WithArgs(["two words", "", "literal;$(not-a-command)"])
            .WithStdin(Stdio.Piped).WithStdout(Stdio.Piped).WithStderr(Stdio.Piped);
        var start = command.Options.ToStartInfo();
        Assert.Equal(ExpectedArguments, start.ArgumentList);
        Assert.True(start.RedirectStandardInput);
        Assert.True(start.RedirectStandardOutput);
        Assert.True(start.RedirectStandardError);
        Assert.False(start.UseShellExecute);
    }
}
