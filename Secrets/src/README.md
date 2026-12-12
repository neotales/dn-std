# Neotales.Secrets

Cryptographic secret generation, explicit in-process masking, and disposable encrypted-buffer value types.

## Generate

```csharp
using System;
using Neotales.Secrets;

var generator = new SecretGenerator().AddDefaults();
string generated = generator.GenerateAsString(16);
Console.WriteLine(generated.Length);
```

The default validator requires at least eight characters and at least one lowercase letter, uppercase letter, digit, and symbol. Generation retries until validation succeeds. If the allowed character set cannot satisfy the validator, or a custom validator never accepts a candidate, the existing API can loop indefinitely. Ensure the length, character set, and validator are mutually compatible. Generation uses a cryptographic random source; no deterministic seed is offered.

Strings and arrays returned by convenience methods are caller-owned copies with ordinary managed-memory lifetime. Prefer mutable buffers where possible and clear them when finished; a string cannot be reliably cleared.

## Mask known values

```csharp
using Neotales.Secrets;

var masker = new SecretMasker();
masker.Add("synthetic-demo-value");
Console.WriteLine(masker.Mask("value=synthetic-demo-value"));
```

The masker only knows values explicitly registered (and derivatives produced by configured callbacks). It is not a secret detector. `SecretMasker.Default` is shared mutable state; prefer a private instance when registrations must remain isolated. Registered values remain retained for that masker’s lifetime; discard the instance when no longer needed. Masking cost depends on text size and registered values; no benchmark is claimed.

## Protected buffers and limits

`Secret<T>`/`ValueSecret<T>` provide a disposable buffer encrypted under a process-local key while stored in the wrapper. This is not protection from code executing in the process: the key is in-process, callers can explicitly unshroud, and plaintext copies/strings can survive independently. Dispose wrappers deterministically. `Use` provides a temporary span that the API clears after the callback; code inside the callback must not retain or copy it if plaintext lifetime matters.

`ISecretHasher` and `ISecretVerifier` are contracts only; this package ships no implementation. `SecureString` convenience methods do not promise meaningful platform protection.

## Dependencies and license

Targets `net11.0`; no project or third-party runtime dependency is declared. See the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
