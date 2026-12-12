# Neotales.Secrets.Keyring

An interface to operating-system credential stores on Windows, macOS, and Linux.

> **Integration requirement:** real-store integration requires a separately configured, isolated, disposable credential store/service. Do not run examples or tests against a personal or production keychain, credential manager, or Secret Service. This guide does not configure or run one.

## Read and write

```csharp
using System;
using Neotales.Secrets;

if (!Keyring.IsOsSupported)
{
    throw new PlatformNotSupportedException("No platform binding is available.");
}

const string service = "sample-app-docs";
const string account = "synthetic-example";
Keyring.SetSecret(service, account, "synthetic-only-value");
string? value = Keyring.GetSecret(service, account);
Console.WriteLine(value is null ? "not found" : "found");
Keyring.DeleteSecret(service, account);
```

Use only a disposable test store when trying this example. Set replaces/sets a service-account entry; delete removes it. `GetSecret` returns `null` when no matching value exists. Store locks, unavailable services, and platform-specific failures are not silently replaced with a file fallback. `IsOsSupported` reports that a platform binding exists, not that the store is available or unlocked.

`GetSecretAsBytes` returns a mutable caller-owned array; clear it when finished. String results are immutable managed strings and cannot be reliably erased. `ListSecrets(service)` returns records that may contain secret values, so treat the whole result as sensitive and do not log or retain it unnecessarily. `IKeyring`/`Keyring.Vault` are the low-level substitution seam; a custom implementation should preserve missing-result, ownership, and failure behavior rather than assuming platform parity.

## Platform requirements and limits

| Platform | Binding | Runtime requirement |
| --- | --- | --- |
| Windows | Credential Manager | Interactive user logon; not suitable for a non-interactive service session |
| macOS | Keychain | An available, unlocked login keychain |
| Linux | libsecret | D-Bus session bus and Secret Service with an unlocked collection |

The operating-system stores have different availability and error behavior. This package does not migrate credentials between platforms. Native store calls and listing depend on external service latency and the number/size of records; no benchmark or cross-platform behavioral equivalence is claimed.

## Dependencies and license

Targets `net11.0`. Runtime native bindings and services are platform facilities, not installed by this package. See the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
