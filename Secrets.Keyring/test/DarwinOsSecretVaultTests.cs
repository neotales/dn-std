using System.Runtime.InteropServices;

using Neotales.Secrets.Darwin;

namespace Neotales.Secrets.Tests
{

    public class DarwinOsSecretVaultTests
    {
        [Fact]
        public void ListSecrets_Returns_Matching_Darwin_Keychain_Items()
        {
            RequireGraphicalKeychainSession();

            var vault = new DarwinOsSecretVault();
            var service = $"NeotalesDarwinList_{Guid.NewGuid():N}";
            var account1 = "user1@example.com";
            var account2 = "user2@example.com";

            try
            {
                vault.SetSecret(service, account1, "secret1");
                vault.SetSecret(service, account2, "secret2");

                var records = vault.ListSecrets(service);

                Assert.Contains(records, static record => record.Account == "user1@example.com");
                Assert.Contains(records, static record => record.Account == "user2@example.com");
            }
            finally
            {
                vault.DeleteSecret(service, account1);
                vault.DeleteSecret(service, account2);
            }
        }

        [Fact]
        public void ListSecrets_Returns_Empty_List_For_Missing_Darwin_Service()
        {
            RequireGraphicalKeychainSession();

            var vault = new DarwinOsSecretVault();
            var service = $"NeotalesDarwinMissing_{Guid.NewGuid():N}";

            var records = vault.ListSecrets(service);

            Assert.Empty(records);
        }

        [Fact]
        public void MissingAndEmptyValuesRemainDistinct()
        {
            RequireGraphicalKeychainSession();
            var vault = new DarwinOsSecretVault();
            var service = $"NeotalesDarwinMissing_{Guid.NewGuid():N}";
            const string account = "synthetic";
            Assert.Null(vault.GetSecret(service, account));
            Assert.Empty(vault.GetSecretAsBytes(service, account));
            vault.DeleteSecret(service, account);
            try
            {
                vault.SetSecret(service, account, string.Empty);
                Assert.Equal(string.Empty, vault.GetSecret(service, account));
            }
            finally
            {
                vault.DeleteSecret(service, account);
            }
        }

        private static void RequireGraphicalKeychainSession()
        {
            Assert.SkipUnless(Environment.GetEnvironmentVariable("DN_STD_DARWIN_KEYRING_LIVE") == "1", "Set DN_STD_DARWIN_KEYRING_LIVE=1 only on an authorized isolated macOS test keychain.");
            Assert.True(RuntimeInformation.IsOSPlatform(OSPlatform.OSX), "The Darwin backend requires macOS.");
            Assert.True(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("SSH_CONNECTION")), "The Darwin backend requires a graphical login session.");
        }
    }
}
