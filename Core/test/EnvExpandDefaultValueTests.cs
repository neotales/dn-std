using Neotales.Results;

namespace Neotales.Tests;

public static class EnvExpandDefaultValueTests
{
    private static EnvExpandOptions Options(IDictionary<string, string> variables) => new()
    {
        GetVariable = key => variables.TryGetValue(key, out var value) ? value : null,
        SetVariable = (key, value) => variables[key] = value,
        GetAllVariables = () => variables,
    };

    [Fact]
    public static void Expand_ExpandsAVariableUsedAsTheDefaultValue()
    {
        var options = Options(new Dictionary<string, string> { ["USER"] = "testuser" });
        Assert.Equal("testuser", Env.Expand("${A:-$USER}", options).ToString());
    }

    [Fact]
    public static void Expand_ExpandsAVariableUsedAsTheDefaultValue_In_TryExpand()
    {
        var options = Options(new Dictionary<string, string> { ["USER"] = "testuser" });
        Result<ReadOnlyMemory<char>> result = Env.TryExpand("${A:-$USER}", options);
        Assert.False(result.HasError);
        Assert.Equal("testuser", result.ValueOrDefault().ToString());
    }

    [Fact]
    public static void Expand_ExpandsAVariableInsideALongerDefaultValue()
    {
        var options = Options(new Dictionary<string, string> { ["USER"] = "testuser" });
        Assert.Equal("prefixtestuser", Env.Expand("${A:-prefix$USER}", options).ToString());
    }

    [Fact]
    public static void UnixAssignment_False_LeavesTheVariableUnassigned()
    {
        var key = "NEOTALES_TEST_" + Guid.NewGuid().ToString("N");
        var original = Environment.GetEnvironmentVariable(key);
        try
        {
            var options = new EnvExpandOptions { UnixAssignment = false };
            Assert.Equal("written", Env.Expand("${" + key + ":=written}", options).ToString());
            Assert.Equal("written", Env.TryExpand("${" + key + ":=written}", options).ValueOrDefault().ToString());
            Assert.Null(Environment.GetEnvironmentVariable(key));
            options.SetVariable = (_, _) => throw new InvalidOperationException("Setter must not be called.");
            Assert.Equal("written", Env.Expand("${" + key + "=written}", options).ToString());
            Assert.Equal("written", Env.TryExpand("${" + key + "=written}", options).ValueOrDefault().ToString());
        }
        finally
        {
            Environment.SetEnvironmentVariable(key, original);
        }
    }

    [Fact]
    public static void Expand_MissingBracedVariableIsEmpty()
    {
        Assert.Equal("beforeafter", Env.Expand("before${NAME}after", Options(new Dictionary<string, string>())).ToString());
    }

    [Fact]
    public static void TryExpand_MissingBracedVariableIsEmpty()
    {
        var result = Env.TryExpand("before${NAME}after", Options(new Dictionary<string, string>()));
        Assert.False(result.HasError);
        Assert.Equal("beforeafter", result.ValueOrDefault().ToString());
    }
}
