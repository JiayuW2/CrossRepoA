# CrossRepoA

.NET Framework 4.8 class library. Top of the CrossRepo dependency graph.

## Dependency graph

```
CrossRepoA --> CrossRepoB --> CrossRepoC --> CrossRepoD
                        `-------------------> CrossRepoD
```

As edges (what each project directly references):

| Project | Directly references |
|---------|---------------------|
| **CrossRepoA** (this) | CrossRepoB |
| CrossRepoB | CrossRepoC, CrossRepoD |
| CrossRepoC | CrossRepoD |
| CrossRepoD | — (leaf) |

CrossRepoA *only* references CrossRepoB. It never names a type from CrossRepoC or CrossRepoD — everything from the deeper layers is reached through `CrossRepoB.BookFacade`, which returns `CrossRepoB.BookSummary` DTOs owned by B.

## Role

Application / service layer. Exposes `CrossRepoA.Services.BookService`, a thin wrapper around `BookFacade`.

## Layout required for build

This repo uses `<ProjectReference>` with relative paths, so all four repos must be cloned as sibling directories:

```
<workspace>/
  CrossRepoA/   <-- this repo
  CrossRepoB/
  CrossRepoC/
  CrossRepoD/
```

## Build

```
MSBuild.exe CrossRepoA\CrossRepoA.csproj /p:Configuration=Release
```

Or open `CrossRepoA.sln` in Visual Studio.

## Related repos

- https://github.com/CrossRepoCanary/CrossRepoB
- https://github.com/CrossRepoCanary/CrossRepoC
- https://github.com/CrossRepoCanary/CrossRepoD
# CrossRepoA
