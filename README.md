# dn-std

A collection of Neotales .NET libraries. Publication of these packages from this
repository has not been verified; the local version is not a release.

## Libraries

- [Neotales.Core](Core/src/README.md)
- [Neotales.Exec](Exec/src/README.md)
- [Neotales.DotEnv](DotEnv/src/README.md)
- [Neotales.Versioning](Versioning/src/README.md)
- [Neotales.Ansi](Ansi/src/README.md)
- [Neotales.Colors.Primitives](Colors.Primitives/src/README.md)
- [Neotales.Secrets](Secrets/src/README.md)
- [Neotales.Secrets.Keyring](Secrets.Keyring/src/README.md)

Shared `cmn` source is compiled into its consumers, not a separate package.
Third-party notices are included with the packages that require them. Exec has
no package icon; packages with their own icon retain it.

## Build

Install .NET SDK 11.0.100, then from this directory run:

```sh
dotnet restore std.slnx --locked-mode
dotnet build std.slnx -c Release --no-restore
dotnet test std.slnx -c Release --no-build
```

Keyring tests may require platform services; see the package documentation.

## Provenance and license

Rehomed from the public `neotales/dn-lib` commit
`2bd3108166c8725275011b49ffeb10cb6aac1d3f` (exported origin revision
`79faf48ab85d23fcdbf64e29924ac0338841cb58`). Licensed under [MIT](LICENSE.md).
