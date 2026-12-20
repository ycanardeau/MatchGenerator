# Aigamo.MatchGenerator

A Roslyn incremental source generator that emits exhaustive `Match` extension
methods for enums and union-like type hierarchies, plus analyzers that guard how
the generated API is used.

## Code style

### Method ordering (dependee-first)

Within a type, define a member *before* the members that depend on it: helpers
and lower-level methods first, the methods that call them afterwards. Read
top-to-bottom, a file introduces each name before it is used — the same
definition-before-use discipline that functional languages (F#, OCaml, ML)
enforce at the language level.

Concretely, the entry point tends to sit at the *bottom*, below the helpers it
orchestrates. For example, in `MatchNamedArgumentsAnalyzer` the `AnalyzeInvocation`
handler is defined before the `Initialize` method that registers it; in
`MatchModelFactory`, `IsDerivedFrom` → `GetDerivedTypes` → `CreateUnionModel` →
`CreateModel` → `Create` runs low-level to high-level down the file.

## Releasing

Releases are cut with [Nx Release](https://nx.dev/features/manage-releases). The version lives in the
root `package.json`, and prereleases are numbered `0.0.1-alpha.N`, which Nx bumps by itself:

```bash
pnpm install
pnpm release prerelease
git push --follow-tags
```

The first alpha, which follows `0.0.0-preview029`, needs `pnpm release prepatch --preid alpha` instead
(giving `0.0.1-alpha.0`): `prerelease --preid alpha` would give `0.0.0-alpha.0`, which sorts before
`0.0.0-preview029`.

`pnpm release` bumps `package.json`, adds an entry to `CHANGELOG.md`, and points `BootstrapVersion` in
`Aigamo.MatchGenerator.csproj` at the version being replaced, then commits and tags `v<version>`.
Pushing the tag runs `release.yml`, which publishes the package. The bootstrap is the previous release
because the new one is only on nuget.org once that workflow has published it. Wait for it to finish
before cutting the next release, or the next one cannot restore its bootstrap.
