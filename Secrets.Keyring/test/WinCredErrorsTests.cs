using Neotales.Secrets.Win32;

namespace Neotales.Secrets.Tests;

public static class WinCredErrorsTests
{
    [Fact]
    public static void EmptyEnumerationIsNotAnError()
    {
        Assert.Empty(WinCredErrors.EnumerationFailure(1168));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(1312)]
    public static void OtherEnumerationFailuresAreNotHidden(int code)
    {
        var error = Assert.Throws<InvalidOperationException>(() => WinCredErrors.EnumerationFailure(code));
        Assert.Contains(code.ToString(System.Globalization.CultureInfo.InvariantCulture), error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public static void MissingReadAndDeleteAreAccepted()
    {
        WinCredErrors.ThrowUnlessNotFound(1168, "ReadCredential");
        WinCredErrors.ThrowUnlessNotFound(1168, "DeleteCredential");
    }

    [Theory]
    [InlineData(5, "ReadCredential")]
    [InlineData(1312, "ReadCredential")]
    [InlineData(5, "DeleteCredential")]
    [InlineData(1312, "DeleteCredential")]
    public static void OtherReadAndDeleteFailuresAreNotHidden(int code, string operation)
    {
        var error = Assert.Throws<InvalidOperationException>(() => WinCredErrors.ThrowUnlessNotFound(code, operation));
        Assert.Contains(operation, error.Message, StringComparison.Ordinal);
    }
}
