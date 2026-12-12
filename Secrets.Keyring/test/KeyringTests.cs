using System.Runtime.InteropServices;

namespace Neotales.Secrets.Tests
{

    public class KeyringTests
    {
        [Fact]
        public void IsOsSupported_ReturnsTrueOnSupportedPlatform()
        {
            RequireAvailableKeyring();
            Assert.True(Keyring.IsOsSupported);
        }

        [Fact]
        public void SetSecret_And_GetSecret_ReturnsCorrectValue()
        {
            RequireAvailableKeyring();

            var service = $"TestService_{Guid.NewGuid():N}";
            var account = "test@example.com";
            var secret = "PLACEHOLDER-not-a-real-secret";

            Keyring.SetSecret(service, account, secret);
            var retrieved = Keyring.GetSecret(service, account);

            Assert.Equal(secret, retrieved);

            Keyring.DeleteSecret(service, account);
        }

        [Fact]
        public void SetSecret_Bytes_And_GetSecretAsBytes_ReturnsCorrectValue()
        {
            RequireAvailableKeyring();

            var service = $"TestService_{Guid.NewGuid():N}";
            var account = "test@example.com";
            var secret = new byte[] { 1, 2, 3, 4, 5 };

            Keyring.SetSecret(service, account, secret);
            var retrieved = Keyring.GetSecretAsBytes(service, account);

            Assert.Equal(secret, retrieved);

            Keyring.DeleteSecret(service, account);
        }

        [Fact]
        public void GetSecret_ReturnsNull_WhenNotFound()
        {
            RequireAvailableKeyring();

            var service = $"NonExistent_{Guid.NewGuid():N}";
            var account = "nonexistent@example.com";

            var result = Keyring.GetSecret(service, account);

            Assert.Null(result);
        }

        [Fact]
        public void GetSecretAsSecureString_ReturnsSecureString()
        {
            RequireAvailableKeyring();

            var service = $"TestService_{Guid.NewGuid():N}";
            var account = "secure@example.com";
            var secret = "PLACEHOLDER-not-a-real-secret";

            Keyring.SetSecret(service, account, secret);
            using var secureString = Keyring.GetSecretAsSecureString(service, account);

            Assert.NotNull(secureString);
            Assert.True(secureString.Length > 0);

            Keyring.DeleteSecret(service, account);
        }

        [Fact]
        public void ListSecrets_ReturnsRecordsForService()
        {
            RequireAvailableKeyring();

            var service = $"ListTestService_{Guid.NewGuid():N}";
            var account1 = "user1@example.com";
            var account2 = "user2@example.com";
            var secret1 = "password1";
            var secret2 = "password2";

            Keyring.SetSecret(service, account1, secret1);
            Keyring.SetSecret(service, account2, secret2);

            var records = Keyring.ListSecrets(service);

            Assert.NotEmpty(records);
            Assert.Contains(records, r => r.Account == account1);
            Assert.Contains(records, r => r.Account == account2);

            Keyring.DeleteSecret(service, account1);
            Keyring.DeleteSecret(service, account2);
        }

        [Fact]
        public void ListSecrets_ReturnsEmptyList_WhenServiceNotFound()
        {
            RequireAvailableKeyring();

            var service = $"NonExistentService_{Guid.NewGuid():N}";

            var records = Keyring.ListSecrets(service);

            Assert.Empty(records);
        }

        [Fact]
        public void WindowsMissingByteReadAndDeleteAreIdempotent()
        {
            RequireAvailableKeyring();
            Assert.SkipUnless(OperatingSystem.IsWindows(), "Windows Credential Manager behavior is platform-specific.");

            var service = $"Missing_{Guid.NewGuid():N}";
            const string account = "synthetic";
            Assert.Null(Keyring.GetSecret(service, account));
            Assert.Empty(Keyring.GetSecretAsBytes(service, account));
            Keyring.DeleteSecret(service, account);
            Keyring.DeleteSecret(service, account);
        }

        [Fact]
        public void DeleteSecret_RemovesSecret()
        {
            RequireAvailableKeyring();

            var service = $"DeleteTestService_{Guid.NewGuid():N}";
            var account = "delete@example.com";
            var secret = "PLACEHOLDER-removed-by-the-test";

            Keyring.SetSecret(service, account, secret);
            Keyring.DeleteSecret(service, account);
            var result = Keyring.GetSecret(service, account);

            Assert.Null(result);
        }

        private static void RequireAvailableKeyring()
        {
            Assert.SkipUnless(Environment.GetEnvironmentVariable("DN_STD_KEYRING_LIVE") == "1", "Set DN_STD_KEYRING_LIVE=1 only on an authorized isolated test store.");
            Assert.True(RuntimeInformation.IsOSPlatform(OSPlatform.Windows) || RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX), "An OS keyring backend is required.");
            Assert.True(Keyring.IsOsSupported, "The OS keyring backend is unavailable.");
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                Assert.False(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DBUS_SESSION_BUS_ADDRESS")), "An isolated Secret Service session is required.");
        }
    }
}
