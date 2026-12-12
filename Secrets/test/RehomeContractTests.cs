namespace Neotales.Secrets.Tests;

public static class RehomeContractTests
{
    [Fact]
    public static void MaskerRedactsRepeatedSyntheticValue()
    {
        var masker = new SecretMasker();
        masker.Add("synthetic-value");
        Assert.Equal("**********/**********", masker.Mask("synthetic-value/synthetic-value"));
    }

    [Fact]
    public static void DisposedSecretCannotBeUnshrouded()
    {
        var value = new Secret<byte>([1, 2, 3]);
        value.Dispose();
        Assert.Throws<ObjectDisposedException>(() => value.UnshroudAsArray());
        value.Dispose();
    }
}
