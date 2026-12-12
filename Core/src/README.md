# Neotales.Core

Shared .NET primitives for results and options, environment operations, collections, text, and filesystem helpers.

The package compiles selected shared `cmn/` source into this assembly; `cmn` is not a separate package or runtime assembly.

## Results and options

`Neotales.Results` provides `Result`, `Result<T>`, `Result<T,E>`, their value-type variants, error types, and mapping/default/expect helpers. `Neotales.Options` represents presence or absence with `Option<T>`, `ValueOption<T>`, `Some<T>`, and `None<T>`.

```csharp
using System;
using Neotales.Results;
using static Neotales.Results.Result;

var result = Ok("12").Map(static value => int.Parse(value));
Console.WriteLine(result.ValueOrDefault(0));
```

Use the result/option operations to preserve absence or failure as data rather than substituting an undocumented sentinel.

## Environment and filesystem

`Env` reads and mutates process (or explicitly selected target) environment variables. `Env.Expand` can perform more than variable replacement depending on `EnvExpandOptions`; command substitution is an execution boundary. Do not expand untrusted templates with command substitution enabled, and do not treat expansion as path containment or authorization.

```csharp
using Neotales;

var expanded = Env.Expand("home=${HOME}");
Console.WriteLine(expanded);
```

`Neotales.IO.Extras` supplies filesystem extensions including recursive copy and Unix permission/ownership operations. `Chmod`, `Chown`, and `LStat` are unsupported on Windows. `Stat` is available there, but Unix-only identifiers in `UnixFileStatus` are `-1`. These helpers do not establish that a path is contained within a trusted root. `DisposableFile` and `DisposableDirectory` own temporary paths and remove them on disposal; dispose them deterministically.

## Other surfaces

- `Neotales.Collections.Generic`: map/list variants; `Map<TValue>` and `StringMap` compare keys without case, while ordered variants preserve insertion order.
- `Neotales.Exec`: command-line argument tokenization (not process execution).
- `Neotales.Text` and `Neotales.Extras`: text and general extension helpers; `StringBuilderCache` is a per-thread cache, not a caller-owned builder.
- `Observer<T>`, `Never`, and `ResourceNotFoundException`: small shared primitives.

These APIs are lower-level building blocks. `CommandArgs` tokenization is not a shell parser and does not execute the resulting tokens.

## Dependencies and license

Targets `net11.0`; shared `cmn/` code is linked into this project. See [third-party notices](THIRD-PARTY-NOTICES.md) and the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
