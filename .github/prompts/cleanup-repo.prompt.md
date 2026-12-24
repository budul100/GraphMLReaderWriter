---
description: Align a C# repository with the common standards
---
# Cleanup Repository

Apply the rules of `.github/copilot-instructions.md`. Do not repeat them, check against them.

## Procedure
1. Determine the project type (NuGet library or application), version and tags. Applications need no package metadata, `Publish.*` or XML documentation. For a Docker application (repository with a `Dockerfile`) also check against `.github/deploy-standard.md`.
2. Read all relevant files. If code arrives in several parts, wait for confirmation that it is complete.
3. List deviations as a compact table. Ask for decisions step by step before changing anything.
4. Step A: configuration and structure. Wait until the developer has built, tested and committed.
5. Step B: renaming of code and tests.
6. Changes to centrally deployed files go into the SolutionTemplates repository.
7. Never claim that build or tests passed without having run them.

## Checklist
- [ ] `global.json`, `Directory.Build.props`, `Directory.Packages.props` present and consistent
- [ ] No `Version` on any `PackageReference`, no `Microsoft.NET.Test.Sdk` or adapters
- [ ] Test projects on xunit.v3 and Microsoft.Testing.Platform
- [ ] Test project named `<Repo>.Tests` (folder, csproj, `.slnx`, namespaces, `InternalsVisibleTo`, README)
- [ ] `.slnx` with solution folders
- [ ] Centrally deployed files up to date
- [ ] `Publish.*` only for NuGet, `<Version>` literal
- [ ] Docker apps: `.github/deploy-standard.md` followed, `*.sh` with LF
- [ ] Namespaces, type names and test names conform
- [ ] README order correct, migration section after a major bump
- [ ] Script for renamed or obsolete files executed (`Remove-Item -Force`)
