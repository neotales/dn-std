namespace Neotales.DotEnv.Tests;

public static class ParityTests
{
    [Fact]
    public static void DuplicateLookupUsesLastValue()
    {
        var document = DotEnvFile.Parse("A=first\nA=last");
        Assert.Equal("last", document.Get("A"));
        Assert.Equal(document.ToDictionary()["A"], document.Get("A"));
    }
}

public static class DotEnvParityContractTests
{
    private static readonly string[] ChangedValues = ["changed", "changed"];
    private static readonly string[] CommentValues = ["note", "empty"];

    [Fact]
    public static void DuplicatesStayOrderedAndSetAndRemoveAffectAll()
    {
        var doc = DotEnvFile.Parse("A=one\nB=keep\nA=two\n");
        Assert.Equal("two", doc.Get("A"));
        Assert.Equal("two", doc.ToDictionary()["A"]);
        Assert.True(doc.TryGetValue("A", out var value));
        Assert.Equal("two", value);
        doc.Set("A", "changed");
        Assert.Equal(ChangedValues, doc.OfType<EnvVariable>().Where(v => v.Key == "A").Select(v => v.Value));
        doc.Merge(DotEnvFile.Parse("A=older\nA=newer"));
        Assert.Equal("newer", doc.Get("A"));
        Assert.Equal("newer", doc.ToDictionary()["A"]);
        Assert.True(doc.Remove("A"));
        Assert.Null(doc.Get("A"));
        Assert.False(doc.ToDictionary().ContainsKey("A"));
        Assert.Equal("keep", doc.Get("B"));
    }

    [Fact]
    public static void ExportAndInlineCommentsSurviveRenderAndClone()
    {
        var doc = DotEnvFile.Parse("export A=one#note\nB=#empty\n");
        var variables = doc.OfType<EnvVariable>().ToArray();
        Assert.True(variables[0].IsExported);
        Assert.False(variables[1].IsExported);
        Assert.Equal("one", doc.Get("A"));
        Assert.Equal("", doc.Get("B"));
        Assert.Equal(CommentValues, doc.OfType<EnvComment>().Select(c => c.Text));
        Assert.All(doc.OfType<EnvComment>(), c => Assert.True(c.IsInline));
        var rendered = doc.ToString();
        Assert.Contains("export A=one # note", rendered, StringComparison.Ordinal);
        Assert.Contains("B= # empty", rendered, StringComparison.Ordinal);
        Assert.True(DotEnvFile.Parse(rendered).OfType<EnvVariable>().First().IsExported);
        Assert.True(doc.ExpandClone(x => x).OfType<EnvVariable>().First().IsExported);
    }

    [Theory]
    [InlineData("\\n", "\n")]
    [InlineData("\\r", "\r")]
    [InlineData("\\t", "\t")]
    [InlineData("\\b", "\b")]
    [InlineData("\\\\", "\\")]
    [InlineData("\\\"", "\"")]
    [InlineData("\\`", "`")]
    [InlineData("\\'", "'")]
    [InlineData("\\u2603", "☃")]
    [InlineData("\\U0001F920", "🤠")]
    [InlineData("\\q", "\\q")]
    [InlineData("\\f", "\\f")]
    [InlineData("\\/", "\\/")]
    [InlineData("\\uXXXX", "\\uXXXX")]
    public static void QuotedEscapeTable(string input, string expected)
    {
        Assert.Equal(expected, DotEnvFile.Parse("A=\"" + input + "\"").Get("A"));
        Assert.Equal(expected, DotEnvFile.Parse("A=`" + input + "`").Get("A"));
    }

    [Fact]
    public static void SingleQuotesAreLiteralAndRejectTrailingSegments()
    {
        Assert.Equal("literal\\path", DotEnvFile.Parse("A='literal\\path'").Get("A"));
        Assert.Throws<DotEnvParseException>(() => DotEnvFile.Parse("A='it\\'s'"));
        Assert.Throws<DotEnvParseException>(() => DotEnvFile.Parse("A=\"x\"y"));
    }

    [Theory]
    [InlineData("A='one\r\ntwo'")]
    [InlineData("A=\"one\r\ntwo\"")]
    [InlineData("A=`one\r\ntwo`")]
    public static void QuotedCrlfNormalizes(string input)
    {
        Assert.Equal("one\ntwo", DotEnvFile.Parse(input).Get("A"));
    }

    [Theory]
    [InlineData("A")]
    [InlineData("A\nB=x")]
    [InlineData("A='unclosed")]
    [InlineData("A=\"unclosed")]
    [InlineData("A=`unclosed")]
    public static void MalformedInputIsNotFabricated(string input)
    {
        Assert.Throws<DotEnvParseException>(() => DotEnvFile.Parse(input));
    }

    [Fact]
    public static void BomWorksOnStringSpanAndStream()
    {
        const string text = "\uFEFFA=value";
        Assert.Equal("value", DotEnvFile.Parse(text).Get("A"));
        Assert.Equal("value", DotEnvFile.Parse(text.AsSpan()).Get("A"));
        using var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(text));
        Assert.Equal("value", DotEnvFile.ParseStream(stream).Get("A"));
        Assert.Throws<DotEnvParseException>(() => DotEnvFile.Parse("\uFEFF\uFEFFA=value"));
        using var doubleBom = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("\uFEFF\uFEFFA=value"));
        Assert.Throws<DotEnvParseException>(() => DotEnvFile.ParseStream(doubleBom));
    }

    [Theory]
    [InlineData(" a ")]
    [InlineData("quote\"and'backtick`")]
    [InlineData("a\\b\\n")]
    [InlineData("#not-comment")]
    [InlineData("line1\nline2\r\nline3")]
    [InlineData("\t\b\f\0")]
    public static void ProgrammaticValuesSurviveRenderAndReparse(string value)
    {
        foreach (var quote in new[] { QuoteStyle.Auto, QuoteStyle.None, QuoteStyle.Single, QuoteStyle.Double, QuoteStyle.Backtick })
        {
            var doc = new EnvDoc();
            doc.Set("A", value, quote);
            Assert.Equal(value, DotEnvFile.Parse(doc.ToString()).Get("A"));
        }
    }

    [Fact]
    public static void TryParseFileReportsMalformedDocument()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "A=\"unclosed");
            var result = DotEnvFile.TryParseFile(path);
            Assert.False(result.IsOk);
            Assert.IsType<DotEnvParseException>(result.Error);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
