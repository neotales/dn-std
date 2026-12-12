# Neotales.Versioning

Semantic Versioning 2.0.0 values and a parser/evaluator for supported version constraints.

## Parse and compare

```csharp
using System;
using Neotales.Versioning;

if (!SemanticVersion.TryParse("2.1.0-rc.1", out var version))
{
    throw new FormatException("Invalid semantic version.");
}

var constraint = VersionConstraint.Parse("^1.2.0 || >=2.0.0 <3.0.0");
Console.WriteLine(version.Prerelease);
Console.WriteLine(constraint.IsSatisfiedBy(SemanticVersion.Parse("2.1.0"))); // True
```

`Parse` throws `FormatException` for invalid input; `TryParse` returns `false`. Major, minor, and patch components are finite non-negative `int` values. Constraint syntax includes `||`, comparison operators, caret/tilde ranges, `x`/`*` wildcards, hyphen ranges, and comma/space conjunctions. It is not npm's full range grammar; unsupported syntax fails rather than being approximated. Bound externally supplied text lengths before parsing: parsing does not expose a caller-configurable size limit.

The constraint parser/evaluator is the low-level API; it evaluates one already selected version and does not fetch versions or solve a dependency set. Prerelease comparison and formatting may allocate; no blanket allocation or speed guarantee is made.

## Dependencies and license

Targets `net11.0`; no project or third-party runtime dependency is declared. See the repository's [MIT license](https://github.com/neotales/dn-lib/blob/dev/LICENSE.md).
