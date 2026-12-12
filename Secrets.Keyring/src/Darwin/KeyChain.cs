using System.Runtime.InteropServices;
using System.Text;

using static Neotales.Secrets.Darwin.NativeMethods;

namespace Neotales.Secrets.Darwin
{

    /// <summary>
    /// Provides a high-level API for interacting with the macOS Keychain.
    /// </summary>
    /// <remarks>
    /// <example>
    /// <code lang="csharp">
    /// KeyChain.SetSecret("MyService", "MyAccount", "MySecret");
    /// </code>
    /// </example>
    /// </remarks>
    public static class KeyChain
    {
        /// <summary>
        /// Lists all secrets for a given service in the Keychain.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <returns>A list of <see cref="KeyringRecord"/> instances.</returns>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// var secrets = KeyChain.ListSecrets("MyService");
        /// </code>
        /// </example>
        /// </remarks>
        public static IReadOnlyList<KeyringRecord> ListSecrets(string service)
        {
            var records = new List<KeyringRecord>();
            nint searchRef = nint.Zero;
            nint attrData = nint.Zero;
            nint attrPtr = nint.Zero;
            nint attrListPtr = nint.Zero;

            try
            {
                var attributeList = new SecKeychainAttributeList
                {
                    Count = 1,
                };

                attrData = Marshal.StringToHGlobalAnsi(service);
                var attribute = new SecKeychainAttribute
                {
                    Tag = SecKeychainAttrType.ServiceItem,
                    Length = (uint)service.Length,
                    Data = attrData,
                };

                attrPtr = Marshal.AllocHGlobal(Marshal.SizeOf<SecKeychainAttribute>());
                Marshal.StructureToPtr(attribute, attrPtr, false);
                attributeList.Attributes = attrPtr;

                attrListPtr = Marshal.AllocHGlobal(Marshal.SizeOf<SecKeychainAttributeList>());
                Marshal.StructureToPtr(attributeList, attrListPtr, false);

                var error = SecKeychainSearchCreateFromAttributes(nint.Zero, SecItemClassGenericPassword, attrListPtr, out searchRef);

                if (DarwinStatus.IsNotFound(error))
                    return records;

                ThrowOnError(error);

                while (true)
                {
                    nint itemRef = nint.Zero;
                    error = SecKeychainSearchCopyNext(searchRef, out itemRef);

                    if (DarwinStatus.IsNotFound(error))
                        break;

                    ThrowOnError(error);

                    if (itemRef == nint.Zero)
                        break;

                    try
                    {
                        var record = GetItemRecord(itemRef, service);
                        records.Add(record);
                    }
                    finally
                    {
                        if (itemRef != nint.Zero)
                            CFRelease(itemRef);
                    }
                }
            }
            finally
            {
                if (attrData != nint.Zero)
                    Marshal.FreeHGlobal(attrData);

                if (attrPtr != nint.Zero)
                    Marshal.FreeHGlobal(attrPtr);

                if (attrListPtr != nint.Zero)
                    Marshal.FreeHGlobal(attrListPtr);

                if (searchRef != nint.Zero)
                    CFRelease(searchRef);
            }

            return records;
        }

        /// <summary>
        /// Deletes a secret from the Keychain.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <param name="account">The account name.</param>
        /// <returns>True if the secret was deleted, otherwise false.</returns>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// KeyChain.DeleteSecret("MyService", "MyAccount");
        /// </code>
        /// </example>
        /// </remarks>
        public static bool DeleteSecret(string service, string account)
        {
            nint passwordData = nint.Zero;
            nint itemRef = nint.Zero;

            try
            {
                var error = SecKeychainFindGenericPassword(
                    nint.Zero,
                    (uint)service.Length,
                    service,
                    (uint)account.Length,
                    account,
                    out _,
                    out passwordData,
                    out itemRef);

                if (DarwinStatus.IsNotFound(error))
                    return false;
                ThrowOnError(error);

                if (itemRef != nint.Zero)
                {
                    error = SecKeychainItemDelete(itemRef);
                    if (DarwinStatus.IsNotFound(error))
                        return false;
                    ThrowOnError(error);

                    return true;
                }

                return false;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
            finally
            {
                if (passwordData != nint.Zero)
                {
                    SecKeychainItemFreeContent(nint.Zero, passwordData);
                }

                if (itemRef != nint.Zero)
                {
                    CFRelease(itemRef);
                }
            }
        }

        /// <summary>
        /// Deletes the first secret found for a given service in the Keychain.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <returns>True if a secret was deleted, otherwise false.</returns>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// KeyChain.DeleteSecret("MyService");
        /// </code>
        /// </example>
        /// </remarks>
        public static bool DeleteSecret(string service)
        {
            nint passwordData = nint.Zero;
            nint itemRef = nint.Zero;

            try
            {
                var error = SecKeychainFindGenericPassword(
                    nint.Zero,
                    (uint)service.Length,
                    service,
                    0,
                    null,
                    out _,
                    out passwordData,
                    out itemRef);

                if (DarwinStatus.IsNotFound(error))
                    return false;
                ThrowOnError(error);

                if (itemRef != nint.Zero)
                {
                    error = SecKeychainItemDelete(itemRef);
                    if (DarwinStatus.IsNotFound(error))
                        return false;
                    ThrowOnError(error);

                    return true;
                }

                return false;
            }
            catch (KeyNotFoundException)
            {
                return false;
            }
            finally
            {
                if (passwordData != nint.Zero)
                {
                    SecKeychainItemFreeContent(nint.Zero, passwordData);
                }

                if (itemRef != nint.Zero)
                {
                    CFRelease(itemRef);
                }
            }
        }

        /// <summary>
        /// Sets a secret in the Keychain as a byte array.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <param name="account">The account name.</param>
        /// <param name="password">The password data as a byte array.</param>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// KeyChain.SetSecret("MyService", "MyAccount", new byte[] { 1, 2, 3 });
        /// </code>
        /// </example>
        /// </remarks>
        public static void SetSecret(string service, string account, byte[] password)
        {
            nint passwordData = nint.Zero;
            nint itemRef = nint.Zero;

            try
            {
                var error = SecKeychainFindGenericPassword(
                    nint.Zero,
                    (uint)service.Length,
                    service,
                    (uint)account.Length,
                    account,
                    out uint _,
                    out passwordData,
                    out itemRef);

                if (!DarwinStatus.IsNotFound(error))
                    ThrowOnError(error);

                if (itemRef != nint.Zero)
                {
                    ThrowOnError(
                        SecKeychainItemModifyAttributesAndData(itemRef, nint.Zero, (uint)password.Length, password),
                        $"Could not update password for {service}/{account}");
                }
                else
                {
                    ThrowOnError(
                        SecKeychainAddGenericPassword(
                            nint.Zero,
                            (uint)service.Length,
                            service,
                            (uint)account.Length,
                            account,
                            (uint)password.Length,
                            password,
                            out itemRef),
                        $"Could not create key chain credential for {service}/{account}");
                }
            }
            finally
            {
                if (passwordData != nint.Zero)
                {
                    SecKeychainItemFreeContent(nint.Zero, passwordData);
                }

                if (itemRef != nint.Zero)
                {
                    CFRelease(itemRef);
                }
            }
        }

        /// <summary>
        /// Sets a secret in the Keychain as a string.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <param name="account">The account name.</param>
        /// <param name="password">The password string.</param>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// KeyChain.SetSecret("MyService", "MyAccount", "MySecret");
        /// </code>
        /// </example>
        /// </remarks>
        public static void SetSecret(string service, string account, string password)
            => SetSecret(service, account, Encoding.UTF8.GetBytes(password));

        /// <summary>
        /// Gets a secret from the Keychain as a string.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <param name="account">The account name.</param>
        /// <returns>The secret value as a string, or null if not found.</returns>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// var secret = KeyChain.GetSecret("MyService", "MyAccount");
        /// </code>
        /// </example>
        /// </remarks>
        public static string? GetSecret(string service, string account)
        {
            var data = FindSecretAsBytes(service, account);
            return data is null ? null : Encoding.UTF8.GetString(data);
        }

        /// <summary>
        /// Gets a secret from the Keychain as a byte array.
        /// </summary>
        /// <param name="service">The name of the service.</param>
        /// <param name="account">The account name.</param>
        /// <returns>The secret value as a byte array.</returns>
        /// <remarks>
        /// <example>
        /// <code lang="csharp">
        /// var secretBytes = KeyChain.GetSecretAsBytes("MyService", "MyAccount");
        /// </code>
        /// </example>
        /// </remarks>
        public static byte[] GetSecretAsBytes(string service, string account)
            => FindSecretAsBytes(service, account) ?? [];

        private static byte[]? FindSecretAsBytes(string service, string account)
        {
            nint passwordData = nint.Zero;
            nint itemRef = nint.Zero;

            try
            {
                var error = SecKeychainFindGenericPassword(
                    nint.Zero,
                    (uint)service.Length,
                    service,
                    (uint)account.Length,
                    account,
                    out uint passwordLength,
                    out passwordData,
                    out itemRef);

                if (DarwinStatus.IsNotFound(error))
                    return null;

                ThrowOnError(error);

                if (passwordLength == 0)
                    return [];

                return NativeMethods.ToByteArray(passwordData, passwordLength);
            }
            finally
            {
                if (passwordData != nint.Zero)
                {
                    SecKeychainItemFreeContent(nint.Zero, passwordData);
                }

                if (itemRef != nint.Zero)
                {
                    CFRelease(itemRef);
                }
            }
        }

        private static KeyringRecord GetItemRecord(nint itemRef, string service)
        {
            string account = GetAccountAttribute(itemRef);
            return new KeyringRecord(service, account);
        }

        private static string GetAccountAttribute(nint itemRef)
        {
            nint tagArrayPtr = nint.Zero;
            nint formatArrayPtr = nint.Zero;
            nint attrListPtr = nint.Zero;

            try
            {
                tagArrayPtr = Marshal.AllocHGlobal(sizeof(SecKeychainAttrType));
                Marshal.Copy([(int)SecKeychainAttrType.AccountItem], 0, tagArrayPtr, 1);

                formatArrayPtr = Marshal.AllocHGlobal(sizeof(int));
                Marshal.Copy([(int)0], 0, formatArrayPtr, 1);

                var attributeInfo = new SecKeychainAttributeInfo
                {
                    Count = 1,
                    Tag = tagArrayPtr,
                    Format = formatArrayPtr,
                };

                var error = SecKeychainItemCopyAttributesAndData(itemRef, ref attributeInfo, nint.Zero, out attrListPtr, out var _, nint.Zero);

                ThrowOnError(error);

                var attrList = Marshal.PtrToStructure<SecKeychainAttributeList>(attrListPtr);
                if (attrList.Count == 0)
                    return string.Empty;

                var attrBytes = ToByteArray(attrList.Attributes, Marshal.SizeOf<SecKeychainAttribute>() * (int)attrList.Count);
                var attributes = ToStructArray<SecKeychainAttribute>(attrBytes);

                if (attributes.Length == 0 || attributes[0].Data == nint.Zero)
                    return string.Empty;

                var accountBytes = ToByteArray(attributes[0].Data, attributes[0].Length);
                return Encoding.UTF8.GetString(accountBytes);
            }
            finally
            {
                if (tagArrayPtr != nint.Zero)
                    Marshal.FreeHGlobal(tagArrayPtr);

                if (formatArrayPtr != nint.Zero)
                    Marshal.FreeHGlobal(formatArrayPtr);

                if (attrListPtr != nint.Zero)
                    SecKeychainItemFreeAttributesAndData(attrListPtr, nint.Zero);
            }
        }
    }
}
