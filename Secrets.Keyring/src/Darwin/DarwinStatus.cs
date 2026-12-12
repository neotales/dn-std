namespace Neotales.Secrets.Darwin;

/// <summary>Security framework status and attribute constants used by the keychain.</summary>
internal static class DarwinStatus
{
    /// <summary>The generic-password service attribute tag.</summary>
    internal const uint ServiceTag = 0x73766365; // kSecServiceItemAttr: 'svce'

    /// <summary>The Security framework's item-not-found status.</summary>
    internal const int ItemNotFound = -25300;

    /// <summary>Determines whether a status means that an item is absent.</summary>
    /// <param name="status">The native status code.</param>
    /// <returns>Whether the item is absent.</returns>
    internal static bool IsNotFound(int status) => status == ItemNotFound;
}
