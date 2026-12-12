# Neotales.DotEnv

Parser and editable document model for dotenv files, preserving comments, ordering, and formatting where possible.

## Parse and edit

```csharp
using System;
using Neotales.DotEnv;

var document = DotEnvFile.Parse("MODE=local\n# retained note\n");
document.Set("MODE", "test");
Console.WriteLine(document.Get("MODE"));
Console.WriteLine(document.ToString());
```

`Parse` throws on invalid syntax. For file parsing, `TryParseFile` returns a `DotEnvResult` containing either the document or its error. Later files passed to `ParseFiles` overlay earlier ones; a `?` suffix makes a missing path optional:

```csharp
var layered = DotEnvFile.ParseFiles(".env", ".env.local?");
```

Parsing does not read or modify the process environment, expand references, or perform command substitution. Expansion is caller-provided (`EnvDoc.Expand`/`ExpandClone`), allowing a separate expansion policy; Core is not a project dependency. `Expand` mutates the document, while `ExpandClone` returns an expanded copy.

## Input and ownership limits

Stream parsing reads the entire stream into memory before parsing; it is not a bounded streaming parser. Bound untrusted input size before passing it in. The stream overloads leave the supplied stream caller-owned. Async `TryParseFileAsync` and `TryParseFilesAsync` return caught exceptions—including cancellation—as result errors; they do not necessarily propagate cancellation as a cancelled task. Avoid logging document contents: values may contain credentials.

`EnvDoc.ToString()` serializes dotenv text. It does not itself write a file or make a multi-file update atomic; the caller owns file I/O and replacement policy.

## Dependencies and license

Targets `net11.0`; no project or third-party runtime dependency is declared. See the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
