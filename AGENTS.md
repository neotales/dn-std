# dn-std

This repository contains eight .NET libraries and linked shared source in `cmn/`. The source snapshot is local-only; do not imply a NuGet release or invent package versions. Use `std.slnx` and preserve the package project references, central settings, public API catalogs, and notices.

## Documentation and review

For documentation work, follow Atlas `standards/documentation.md`, `standards/git.md`, and `standards/code-ergonomics.md`, plus the Neotales .NET README style guide. Keep public usage guidance in the affected package README; never copy internal review notes or secrets into this repository. Check examples against the committed public API catalogs and verify relative links. Do not change source APIs as part of documentation-only work.

Use the `documentor` persona for project documentation, with `reviewer` for contract review, `qa` for verification planning, and `security-auditor` for security design review when relevant. Load an applicable project/global skill when a task matches one; do not assume a skill's advice replaces checking the actual API or standards.

Every API review has four equal checks:

1. **API and hooks:** verify caller-visible semantics, defaults, absence, ownership, failures, and intended low-level extension points against the public catalog and source.
2. **Performance:** distinguish measured results from code-based cost expectations; do not claim speed or allocation guarantees without measurements.
3. **Memory:** check buffering bounds, copies, cleanup, secret lifetime, and caller-owned versus library-owned resources.
4. **Security design:** assess trust boundaries and misuse limits; never use real credentials or an actual credential store for tests.

## Build and test

Install .NET SDK 11.0.100. From the repository root, restore/build before running tests:

```sh
dotnet restore std.slnx --locked-mode
dotnet build std.slnx -c Release --no-restore
dotnet test --solution std.slnx -c Release --no-build
```

After changing any `PackageVersion` in `Directory.Packages.props`, run
`dotnet restore std.slnx` to regenerate all affected lockfiles. Commit those
changes with the version change and verify `dotnet restore std.slnx --locked-mode`.

The keyring integration requires a separately configured, isolated, disposable operating-system credential service/store. Never run keyring integration against a personal or production store; do not silently skip the required capability lane. No store is configured by these instructions, and it must not be run as part of ordinary documentation validation.

Do not commit credentials, publish packages, tag, or push without authorization.
