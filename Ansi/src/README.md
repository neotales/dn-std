# Neotales.Ansi

Helpers that return terminal strings decorated with ANSI escape sequences, plus local terminal capability detection.

## Use

```csharp
using System;
using static Neotales.Ansi;

Console.WriteLine(Bold(Green("completed")));
Console.WriteLine(Rgb(0xff7b00, "orange"));
```

The helpers return strings; they do not write to standard output. Callers choose where and when to write the result. Returned decorated strings are new string values when styling is enabled; `AnsiMode.None` returns undecorated text. This is formatting, not sanitization: untrusted control characters in input are not made safe for terminal display.

`AnsiSettings.Current` is mutable process-wide state read by the helpers. Independent libraries in one process can affect one another by changing it. Prefer setting it once at application startup; tests that override it must save and restore the prior value, including on failure.

## Detection and limits

`AnsiDetector.Detect()` reads local process environment variables (`TERM`, `GNOMESTACK_TERM`, and `ConEmuANSI`) and may enable virtual-terminal processing on a Windows console. It cannot discover remote or embedded terminal capabilities. Windows console configuration does not apply to redirected output; the caller is responsible for deciding whether escape sequences should be emitted in that context.

`AnsiCodes` exposes raw code strings for callers that need lower-level composition. `AnsiMode.None` is the explicit escape hatch for plain output. Every formatted result is a string; no benchmark is claimed.

## Dependencies and license

Targets `net11.0`; references [Neotales.Colors.Primitives](../../Colors.Primitives/src/README.md) for colour values. See the package's [third-party notices](THIRD-PARTY-NOTICES.md) and the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
