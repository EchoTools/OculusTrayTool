# Oculus Tray Tool

A Windows system-tray utility for Oculus / meta horizon PCVR. It applies per-game settings (supersampling, ASW, FOV and more) automatically when a game starts, among other things. 

Originally made by ApollyonVR, now maintained by Germ

## Requirements

- Windows 10 or 11
- .NET Framework 4.8 or later
- The Meta Horizon (Oculus) PC app
- Administrator rights: Oculus Tray Tool needs to run as administrator to control the Oculus service and apply settings.

## Installing

1. Download the latest `OculusTrayTool-x.y.z.zip` from [Releases](https://github.com/EchoTools/OculusTrayTool/releases).
2. Extract it to a folder you'll keep, for example `C:\Tools\OculusTrayTool`.
3. Run `OculusTrayTool.exe` as administrator.

**Upgrading from ApollyonVR's 0.87.8.0:** quit Oculus Tray Tool and extract the zip's contents over your existing install folder.

# Building from source

Requires Visual Studio 2026 with the **.NET desktop development** workload, or the Visual Studio Build Tools 2026 with the **.NET desktop build tools** workload. The .NET Framework 4.8 reference assemblies are downloaded from NuGet during the build.

## Building from Visual Studio
1. Open the `.slnx` in Visual studio
2. Change `Debug` to `Release` at the top
3. Hit `Build` and then `Build Solution`

Resulting binaries will be in `src/OculusTrayTool/bin/Release/net48/`

## Building from the CLI

open **Developer PowerShell for VS** from the Start menu, `cd` to the repo folder, and run:

```shell
msbuild OculusTrayTool.slnx -restore -p:Configuration=Release
```

The runnable app is written to `src\OculusTrayTool\bin\Release\net48\`, with everything from `bundle\` copied next to the exe.

`dotnet build` isn't supported: the forms' embedded images need the .NET Framework resource generator

## Releasing

1. Set the new version in `src/OculusTrayTool/Properties/AssemblyInfo.cs` (`AssemblyVersion`, `AssemblyFileVersion` and `AssemblyInformationalVersion`) and commit it.
2. Push a tag named `v` plus that version, for example `v0.88.0`.
3. GitHub Actions builds the app and creates a draft release with `OculusTrayTool-0.88.0.zip` attached. Write the release notes and publish it; the in-app updater only sees published releases.

The build fails if the tag doesn't match the version, because the updater compares the two.

To make the zip yourself, build in Release and run `.\scripts\package.ps1`; the zip is written to `artifacts\`.

## Credits

- **ApollyonVR**: original author of Oculus Tray Tool.
- **Germ**: current maintainer.

