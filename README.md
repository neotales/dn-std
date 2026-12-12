# dn-std

Eight .NET libraries for shared primitives, command execution, dotenv files, semantic versions, colours, and secrets.

> **Status:** This source archive is a local development snapshot, not a published NuGet release. No package version is offered here for consumers to install from a registry.

## Requirements and setup

The projects target `net11.0`. Install the .NET SDK **11.0.100** (pinned, no roll-forward) from the [.NET download page](https://dotnet.microsoft.com/download/dotnet/11.0), then run from the repository root:

```sh
dotnet --version
dotnet restore std.slnx --locked-mode
dotnet build std.slnx -c Release --no-restore
dotnet test --solution std.slnx -c Release --no-build
```

After changing any `PackageVersion` in `Directory.Packages.props`, run
`dotnet restore std.slnx` to regenerate all affected lockfiles. Commit those
changes with the version change and verify `dotnet restore std.slnx --locked-mode`.

The test command expects the Release build to have completed first. `cmn/` contains linked shared source compiled into selected consumers; it is not a separate runtime assembly. The solution includes library and test projects.

## Use from local source

Until a release is published, reference a project from a consumer project file. Replace the path with the location of this checkout:

```xml
<ItemGroup>
  <ProjectReference Include="/absolute/path/to/dn-std/Versioning/src/Neotales.Versioning.csproj" />
</ItemGroup>
```

Use the project matching the desired library; inspect its project file for transitive project references. Do not treat the local `0.0.0-local.1` build version as a released package version.

## Libraries

- [Neotales.Core](Core/src/README.md)
- [Neotales.Exec](Exec/src/README.md)
- [Neotales.DotEnv](DotEnv/src/README.md)
- [Neotales.Versioning](Versioning/src/README.md)
- [Neotales.Ansi](Ansi/src/README.md)
- [Neotales.Colors.Primitives](Colors.Primitives/src/README.md)
- [Neotales.Secrets](Secrets/src/README.md)
- [Neotales.Secrets.Keyring](Secrets.Keyring/src/README.md)

Package notes identify project references and platform requirements. Ansi references Colors.Primitives; Exec references Core. Core and Ansi include package-specific third-party notices; see their package guides.

## Provenance

These eight libraries were rehomed from public neotales/dn-lib commit `2bd3108166c8725275011b49ffeb10cb6aac1d3f` (exported origin revision `79faf48ab85d23fcdbf64e29924ac0338841cb58`), preserving package IDs, public API catalogs, tests, notices, and `cmn` linked source.

## License

The repository is licensed under [MIT](LICENSE.md).
