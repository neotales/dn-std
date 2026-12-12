namespace Neotales.Secrets.Tests;

public static class RehomeContractTests
{
    [Fact]
    public static void RecordsPreserveEmptyAndSyntheticValuesWithoutStore()
    {
        var empty = new KeyringRecord("", "", "");
        var value = new KeyringRecord("service", "account", "synthetic");
        Assert.Equal(string.Empty, empty.Secret);
        Assert.Equal("service", value.Service);
        Assert.Equal("account", value.Account);
        Assert.Equal("synthetic", value.Secret);
    }

    [Fact]
    public static void DefaultRecordDiffersFromConstructedEmptyRecord()
    {
        var value = default(KeyringRecord);
        Assert.Null(value.Service);
        Assert.Null(value.Account);
        Assert.Null(value.Secret);
        Assert.Equal(string.Empty, new KeyringRecord(null!, null!).Service);
    }
}
