# Rotor Resource Linker

**Rotor** is a Roslyn source generator that links arbitrary resource files directly into your C# assembly at **compile time**, exposing each one as a strongly-typed `byte[]` property. No `.resx` files, no `Assembly.GetManifestResourceStream` string lookups, no runtime dependencies — just add a file to a folder and reference it from code.

```csharp
using System.Linker;

byte[] logo = Resources.Logo;
```

## How it works

Rotor is a .NET analyzer (`Rotor.csproj`, targeting `netstandard2.0`) that hooks into the Roslyn compiler via `AdditionalFiles`. During each build it:

1. Reads every file registered as an `AdditionalFiles` item.
2. Strips a leading UTF-8 byte order mark (BOM), if present.
3. Emits a generated `internal static class Resources` in the `System.Linker` namespace, with one `internal static byte[]` property per file, containing the file's raw bytes as a byte array literal.

The generated source is compiled straight into your assembly — the files themselves are never shipped alongside your output; their contents are baked into the IL.

## Requirements

- .NET SDK with Roslyn source generator support (the sample project targets `net8.0`; the generator itself targets `netstandard2.0`, so it works with any modern SDK-style project).
- C#.

## Setup

Rotor isn't published as a NuGet package — it's referenced as a project, acting purely as a build-time analyzer with nothing added to your runtime output.

### 1. Get the source

Clone this repo (or add it as a submodule) alongside the project you want to add resources to:

```
MyProject/
├── MyApp/
│   └── MyApp.csproj
└── Rotor/
    └── Rotor/
        └── Rotor.csproj
```

### 2. Reference `Rotor.csproj` as an analyzer

In `MyApp.csproj`, add a `ProjectReference` to `Rotor.csproj` with `OutputItemType="Analyzer"` and `ReferenceOutputAssembly="false"`. This runs Rotor at build time without pulling its assembly into your output:

```xml
<ItemGroup>
  <ProjectReference Include="..\Rotor\Rotor\Rotor.csproj"
                     OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
</ItemGroup>
```

Adjust the relative path to wherever `Rotor.csproj` actually lives relative to your project.

### 3. Register your resource files

Add an `<ItemGroup>` that tells Rotor which files to include as `AdditionalFiles`:

```xml
<ItemGroup>
  <AdditionalFiles Include="Resources\*.*" />
</ItemGroup>
```

### 4. Create a `Resources` folder and drop files into it

```
MyApp/
├── MyApp.csproj
└── Resources/
    ├── Config.json
    ├── Help.md
    └── Logo.png
```

Any file type is supported — text, binary, images, archives, whatever you need bundled into the assembly.

That's the whole setup. Build the project and Rotor generates the `Resources` class for you.

## Usage

Import the generated namespace and reference files by name:

```csharp
using System.Linker;
using System.Text;

byte[] config = Resources.Config;
string help = Encoding.UTF8.GetString(Resources.Help);
byte[] logoBytes = Resources.Logo;
```

Every resource is exposed as `byte[]`, so for non-binary files you decode them yourself (`Encoding.UTF8.GetString`, `System.Text.Json.JsonSerializer.Deserialize`, loading into a `MemoryStream` for an image library, etc.):

```csharp
using System.Drawing;
using System.Linker;

using MemoryStream ms = new(Resources.Image);
Bitmap bitmap = new(ms);
```

### Name mapping rules

The generated property name is derived from the file name **without its extension**:

- Only letters and digits are kept — everything else (spaces, dashes, punctuation) is stripped. `My-File (1).txt` → `Resources.MyFile1`.
- If the resulting name doesn't start with a letter, an underscore is prepended.
- If the file name has no alphanumeric characters at all, the property is named `_`.
- The extension is **not** part of the generated name, so `Config.json` and `Config.txt` in the same folder would collide — keep resource file names unique regardless of extension.

### Viewing generated output

To inspect the generated `Resources` class (helpful for debugging name collisions), the sample/consuming project can enable:

```xml
<PropertyGroup>
  <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
  <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\Generated</CompilerGeneratedFilesOutputPath>
</PropertyGroup>
```

The file is written as `RotorLinker.g.cs` under that output path.

## Sample project

`Rotor.Sample/` is a working example: it references `Rotor.csproj` as an analyzer, embeds a `.txt`, `.json`, and `.bmp` file from its `Resources/` folder, and reads them back via the generated `Resources` class. Open `Rotor.sln`, set `Rotor.Sample` as the startup project, and run it to see it in action.

## License

Apache License 2.0 — see [LICENSE.md](LICENSE.md).
