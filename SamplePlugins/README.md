# SDK samples and usage recipes

The source examples build against SDK **1.66.0**. `Arclyra.PluginTemplate` retains its minimal host **78.0** baseline, while `Arclyra.SamplePlugin` requires host **166.0** for its New Story Wizard tutorial. Its source-bound generator separately requires host 92. [SDK recipes](Arclyra.SdkExamples/README.md) cover summary progress, source-bound generation, prompt-review progress, working-draft IDs, Kitty help and Kitty tutorials. Choose the minimum host for the newest API your plugin calls.

Build the local SDK package first if 1.66.0 is unavailable from your configured NuGet feed. From the repository root on Windows with .NET 8:

```powershell
dotnet pack src/Arclyra.PluginSdk/Arclyra.PluginSdk.csproj -c Release -o artifacts/nuget -p:GeneratePackageOnBuild=false
dotnet restore SamplePlugins/Arclyra.PluginTemplate/Arclyra.PluginTemplate.csproj --source ./artifacts/nuget --source https://api.nuget.org/v3/index.json
dotnet build SamplePlugins/Arclyra.PluginTemplate/Arclyra.PluginTemplate.csproj -c Release --no-restore
dotnet restore SamplePlugins/Arclyra.SamplePlugin/Arclyra.SamplePlugin.csproj --source ./artifacts/nuget --source https://api.nuget.org/v3/index.json
dotnet build SamplePlugins/Arclyra.SamplePlugin/Arclyra.SamplePlugin.csproj -c Release --no-restore
dotnet build SamplePlugins/Arclyra.SdkExamples/Arclyra.SdkExamples.csproj -c Release
```

The template and sample use the SDK's bundled packaging helper. Package references exclude the SDK's runtime assembly, and the helper excludes host-shared DLLs from `.arcplugin` staging. Template source/manifest versions are **0.1.4**, and SamplePlugin source/manifest versions are **1.7.0**. Customize the ID, metadata, minimum host and capabilities for your own plugin before distribution.

The signed/unsigned archives under `packaged/` are historical **sample 1.6.0** binaries; the folder and every archive remain untouched. They do not contain the updated source or demonstrate the current SDK. Build a fresh unsigned development package from source; obtain your own developer identity for signing. Existing signatures must not be reused for modified content.
