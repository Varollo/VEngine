# VEngine

**VEngine** is a game engine written in C#. The engine core does not depend on any graphics framework; integration with [MonoGame](https://monogame.net/) lives in a separate module, **VEngine.XNA**.

## Solution structure

```
ROOT_FOLDER/
├── VEngine/                 # Core library (engine core)
│   └── VEngine.csproj
├── VEngine.XNA/             # MonoGame integration module
│   └── VEngine.XNA.csproj
├── Tests/
│   ├── VEngine.Tests/       # Unit tests for the core library
│   │   └── VEngine.Tests.csproj
│   └── VEngine.XNA.Tests/   # Unit tests for the MonoGame integration
│       └── VEngine.XNA.Tests.csproj
└── VEngine.slnx             # Solution containing all projects
```

| Project       | Type    | Description                                                         |
|---------------|---------|---------------------------------------------------------------------|
| `VEngine`     | Library | Engine core, independent of platform and graphics backend.          |
| `VEngine.XNA` | Library | VEngine implementation on top of MonoGame 3.8.6.1. Depends on `VEngine`. |
| `VEngine.Tests` | Test (xUnit) | Unit tests for `VEngine`. |
| `VEngine.XNA.Tests` | Test (xUnit) | Unit tests for `VEngine.XNA`. |

## Requirements

- A [.NET SDK](https://dotnet.microsoft.com/download) compatible with MonoGame 3.8.6.1
- Visual Studio 2022 (17.13+), JetBrains Rider, or the `dotnet` CLI with `.slnx` support
- **VEngine.XNA only:** [MonoGame](https://monogame.net/) **3.8.6.1**

## Building

From the root folder:

```bash
dotnet restore VEngine.slnx
dotnet build VEngine.slnx -c Release
```

To build a single project:

```bash
dotnet build VEngine/VEngine.csproj
dotnet build VEngine.XNA/VEngine.XNA.csproj
```

## Running the tests

Run every test in the solution from the root folder:

```bash
dotnet test VEngine.slnx
```

Run a single test project:

```bash
dotnet test Tests/VEngine.Tests/VEngine.Tests.csproj
dotnet test Tests/VEngine.XNA.Tests/VEngine.XNA.Tests.csproj
```

Run a subset of tests with a filter:

```bash
# All tests in one class
dotnet test VEngine.slnx --filter "FullyQualifiedName~VEngine.Tests.UnitTest1"

# A single test method
dotnet test VEngine.slnx --filter "FullyQualifiedName=VEngine.Tests.UnitTest1.Test1"
```

Collect code coverage (via the included `coverlet.collector`):

```bash
dotnet test VEngine.slnx --collect:"XPlat Code Coverage"
```

Coverage reports are written as `coverage.cobertura.xml` under each test project's `TestResults/` folder.

Tests can also be run from the Test Explorer in Visual Studio or the Unit Tests window in Rider.

## Using it in a project

### Core only

Add a reference to `VEngine`:

```bash
dotnet add <YourProject>.csproj reference path/to/VEngine/VEngine.csproj
```

### With MonoGame

In a MonoGame 3.8.6.1 project, reference `VEngine.XNA` (it already brings in `VEngine` as a dependency):

```bash
dotnet add <YourGame>.csproj reference path/to/VEngine.XNA/VEngine.XNA.csproj
```

Make sure your game uses the same MonoGame package version as VEngine.XNA:

```xml
<ItemGroup>
  <PackageReference Include="MonoGame.Framework.DesktopGL" Version="3.8.6.1" />
</ItemGroup>
```

> Replace `DesktopGL` with the platform you target (for example, `WindowsDX`).

## Architecture

```
┌──────────────────────┐
│      Your game       │
└──────────┬───────────┘
           │
┌──────────▼───────────┐
│     VEngine.XNA      │  ← MonoGame backend (rendering, input, audio, content)
└──────────┬───────────┘
           │
┌──────────▼───────────┐
│       VEngine        │  ← core: logic, abstractions, engine systems
└──────────────────────┘
```

- **VEngine** does not reference MonoGame. Game code that uses only the core can later run on other backends.
- **VEngine.XNA** implements the core abstractions using MonoGame/XNA types.