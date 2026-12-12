# Neotales.Colors.Primitives

Immutable colour value types and explicit conversions between supported colour spaces.

## Use

```csharp
using System;
using Neotales.Colors;

var rgb = new Rgb(255, 128, 64);
Console.WriteLine(new Hex(rgb.R, rgb.G, rgb.B));

if (Hexa.TryParse("#0F66F3CC", out var parsed))
{
    var rgba = new Rgba(parsed.R, parsed.G, parsed.B, (byte)parsed.A);
    Console.WriteLine(rgba.A);
}

var lab = rgb.ToLab();
var roundTrip = lab.ToRgb();
Console.WriteLine(roundTrip.R);
```

`Hex`/`Hexa` parsing accepts the documented hexadecimal forms; `TryParse` reports invalid input as `false`, while `Parse` throws `FormatException`. Alpha and colour components do not share one validation policy: `Alpha` rejects out-of-range values, while wide-gamut component constructors clamp to their supported range. Do not assume that all inputs, including non-finite floating-point values, are validated identically; consult the specific type contract.

## Scope and escape hatches

The library has no rendering, blending, terminal I/O, or ICC-profile management. It provides selected conversion methods, not every source/destination pair; convert through `Rgb` when no direct conversion exists. Conversions use the implementation's fixed formulas and floating-point arithmetic; no accuracy or performance benchmark is claimed. `IRgb`, `IRgba`, and `IArgb` are low-level channel-reading interfaces for APIs accepting multiple concrete types.

## Dependencies and license

Targets `net11.0`; no project or third-party runtime dependency is declared. See the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
