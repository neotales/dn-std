namespace Neotales.Tests;

public static class BashExpansionRegressionTests
{
    [Fact]
    public static void DefaultWordExpandsFromTheSelectedWord()
    {
        var options = new EnvExpandOptions { GetVariable = key => key == "USER" ? "synthetic" : null };
        Assert.Equal("prefixsynthetic", Env.Expand("${A:-prefix$USER}", options).ToString());
    }
}

public static class BashOperatorTests
{
    [Theory]
    [InlineData("${A:-prefix$WORD}", null, "prefixvalue")]
    [InlineData("${A:-prefix$WORD}", "", "prefixvalue")]
    [InlineData("${A:-prefix$WORD}", " ", " ")]
    [InlineData("${A-prefix$WORD}", "", "")]
    [InlineData("${A-prefix$WORD}", null, "prefixvalue")]
    [InlineData("${A:+prefix$WORD}", null, "")]
    [InlineData("${A:+prefix$WORD}", "", "")]
    [InlineData("${A:+prefix$WORD}", "set", "prefixvalue")]
    [InlineData("${A+prefix$WORD}", "", "prefixvalue")]
    [InlineData("${A+prefix$WORD}", null, "")]
    [InlineData("${A:-${WORD:-fallback}}", null, "value")]
    [InlineData("${A:-${MISSING:-fallback}}", null, "fallback")]
    [InlineData("${A:-${MISSING:?must not run}}", "set", "set")]
    [InlineData("${A?required}", "", "")]
    [InlineData("${A}", null, "")]
    [InlineData("$_NAME", null, "underscore")]
    public static void BothEntryPointsMatchShellSelection(string template, string? initial, string expected)
    {
        var options = new EnvExpandOptions
        {
            GetVariable = key => key switch { "A" => initial, "WORD" => "value", "_NAME" => "underscore", _ => null },
        };
        Assert.Equal(expected, Env.Expand(template, options).ToString());
        var result = Env.TryExpand(template, options);
        Assert.False(result.HasError);
        Assert.Equal(expected, result.ValueOrDefault().ToString());
    }

    [Theory]
    [InlineData("${A:=prefix$WORD}", null, "prefixvalue", true)]
    [InlineData("${A:=prefix$WORD}", "", "prefixvalue", true)]
    [InlineData("${A=prefix$WORD}", "", "", false)]
    [InlineData("${A=prefix$WORD}", null, "prefixvalue", true)]
    public static void AssignmentUsesExpandedWord(string template, string? initial, string expected, bool assigned)
    {
        foreach (var useTry in new[] { false, true })
        {
            var variables = new Dictionary<string, string> { ["WORD"] = "value" };
            if (initial is not null)
                variables["A"] = initial;
            var writes = 0;
            var options = new EnvExpandOptions
            {
                GetVariable = key => variables.TryGetValue(key, out var value) ? value : null,
                SetVariable = (key, value) => { variables[key] = value; writes++; },
            };
            var actual = useTry ? Env.TryExpand(template, options).ValueOrDefault().ToString() : Env.Expand(template, options).ToString();
            Assert.Equal(expected, actual);
            Assert.Equal(assigned ? 1 : 0, writes);
            if (assigned)
                Assert.Equal(expected, variables["A"]);
        }
    }

    [Theory]
    [InlineData("${A:?need $WORD}", null)]
    [InlineData("${A:?need $WORD}", "")]
    [InlineData("${A?need $WORD}", null)]
    public static void ErrorWordsExpandAndBothEntryPointsReportError(string template, string? initial)
    {
        var options = new EnvExpandOptions { GetVariable = key => key == "A" ? initial : key == "WORD" ? "value" : null };
        var error = Assert.Throws<EnvironmentException>(() => Env.Expand(template, options));
        Assert.Equal("need value", error.Message);
        var result = Env.TryExpand(template, options);
        Assert.True(result.TryGetError(out var tryError));
        Assert.IsType<EnvironmentException>(tryError.Exception);
        Assert.Equal(error.Message, tryError.Message);
    }

    [Fact]
    public static void DisabledCustomErrorUsesGenericMessage()
    {
        var options = new EnvExpandOptions { GetVariable = _ => null, UnixCustomErrorMessage = false };
        var error = Assert.Throws<EnvironmentException>(() => Env.Expand("${A:?custom}", options));
        Assert.DoesNotContain("custom", error.Message, StringComparison.Ordinal);
        Assert.Contains("A", error.Message, StringComparison.Ordinal);
        Assert.True(Env.TryExpand("${A:?custom}", options).HasError);
    }

    [Fact]
    public static void NestedErrorAndUnclosedInterpolationAreReportedByBothEntryPoints()
    {
        var options = new EnvExpandOptions { GetVariable = _ => null };
        var nested = Assert.Throws<EnvironmentException>(() => Env.Expand("${A:-${B:?required}}", options));
        Assert.Equal("required", nested.Message);
        Assert.True(Env.TryExpand("${A:-${B:?required}}", options).HasError);
        Assert.Throws<EnvironmentException>(() => Env.Expand("${A:-${B}", options));
        Assert.True(Env.TryExpand("${A:-${B}", options).HasError);
    }
}
