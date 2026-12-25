# Arclyra Plugin Template

This project is a minimal starting point for Arclyra Writing Studio plugin developers. It builds a WPF class library that implements `IArclyraPlugin`, includes a `plugin.json` manifest, and packages the output as an `.arcplugin` archive through the Arclyra Plugin SDK targets.

## Customize the template

Before publishing a plugin, update these values:

1. Rename the project, namespace, assembly, and `PluginTemplatePlugin` type.
2. Replace the example reverse-DNS plugin id in `PluginTemplatePlugin.Id` and `plugin.json`.
3. Update `plugin.json` metadata such as `name`, `version`, `description`, `author`, `entryAssembly`, and `entryType`.
4. Add only the capabilities your plugin needs. See [capabilities](../../capabilities.md) for available capability constants and extension points.
5. Add commands, UI registrations, event subscriptions, or Smart Builder integrations in `InitializeAsync`.

## Build

From the repository root, run:

```bash
dotnet build SamplePlugins/Arclyra.PluginTemplate/Arclyra.PluginTemplate.csproj
```

The SDK packaging target runs `package-arcplugin.ps1` after build and writes an `.arcplugin` archive to the project output folder when packaging is enabled.

## Signing and unsigned installs

Before distributing your `.arcplugin` publicly, sign it with `Arclyra.PluginSignTool` so Arclyra Writing Studio can associate the package with your validated developer identity and detect package tampering. Signed packages let Arclyra show the validated developer name from the signature metadata during installation and plugin management.

Arclyra Writing Studio supports installing unsigned plugin packages for development and private sharing, but users must complete an extra confirmation step. Unsigned packages display **Unknown author** even if `plugin.json` includes an `author` value.

The template references SDK **1.66.0**. Its minimal entry point does not use later optional APIs, so its manifest deliberately retains the **78.0** baseline. Set `minHostVersion` to the newest API your implementation actually calls: 86 for typed summary progress, 92 for source-bound generation, 115 for `CurrentDraftId`, 150 for Kitty help registration, or 166 for Kitty tutorials. Trusted-only Arclyra AI onboarding (134/136), Kitty chat (140), and prompt review (102/104) are not available to ordinary plugins. [SDK recipes](../Arclyra.SdkExamples/README.md) include Kitty help and tutorials. See the [installable sample](../Arclyra.SamplePlugin/README.md#kitty-tutorial-in-the-new-story-wizard) for a tutorial attached to a wizard card and the [prompt context guide](../../prompt-context-api.md) for opt-in prompt-detail examples. Pack the SDK locally if version 1.66.0 is not on your NuGet feed; see [sample build commands](../README.md). The package excludes the host-owned SDK DLL. The template's `0.1.4` version is an example plugin version, not the SDK version.
