namespace Neotales.Secrets.Win32;

/// <summary>Maps Windows credential manager error codes without calling the native store.</summary>
internal static class WinCredErrors
{
    private const int ErrorNotFound = 1168;

    /// <summary>Maps an enumeration failure to its result or error.</summary>
    /// <param name="errorCode">The Windows error code.</param>
    /// <returns>The enumeration result.</returns>
    internal static WinCredSecret[] EnumerationFailure(int errorCode)
    {
        ThrowUnlessNotFound(errorCode, "EnumerateCredentials");
        return [];
    }

    /// <summary>Allows a missing credential and throws for other native failures.</summary>
    /// <param name="errorCode">The Windows error code.</param>
    /// <param name="operation">The native operation name.</param>
    internal static void ThrowUnlessNotFound(int errorCode, string operation)
    {
        if (errorCode != ErrorNotFound)
            throw new InvalidOperationException($"{operation} failed with error code {errorCode}");
    }
}
