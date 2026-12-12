# Neotales.Exec

Process execution helpers with argument-based commands, output capture, piping, and script-specific wrappers.

## Run a command

```csharp
using System;
using Neotales.Exec;

var output = new Command(["dotnet", "--version"]).Output();
output.ThrowOnBadExit();
Console.WriteLine(output.Text().Trim());
```

Argument-based commands start an executable with arguments; they do not implicitly pass a command line through a shell. Script wrappers such as `PwshCommand` are explicit shell/runtime integrations and depend on that executable being installed and configured.

`Output()` captures redirected output into byte arrays; the capture APIs buffer all output and do not impose an output-size limit. Large or unbounded output can consume substantial memory. Prefer the `ChildProcess` streaming methods (`PipeTo`, `PipeErrorTo`, and related methods) when output must be consumed incrementally. Output and command callbacks may carry sensitive data; avoid logging them.

`Command` supports the lower-level options and process hooks for callers that need custom stdio, working directory, or lifecycle control. A `ChildProcess` created from a supplied `Process` owns and disposes that process. Dispose process handles and any streams the caller acquires. Cancellation/termination does not imply rollback of side effects already performed by the child.

Piping connects process streams; the caller remains responsible for checking pipeline exit statuses and disposing/closing any caller-owned input/output resources.

## Dependencies and license

Targets `net11.0`; references [Neotales.Core](../../Core/src/README.md). Script wrappers require their selected external command (for example, PowerShell) at runtime; the library does not install those tools. See the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
