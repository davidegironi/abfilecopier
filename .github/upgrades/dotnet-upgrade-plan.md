# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade ABFileCopier/ABFileCopier.csproj
4. Upgrade ABFileCopier.Test/ABFileCopier.Test.csproj
5. Upgrade ABFileCopierSer/ABFileCopierSer.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Aggregate NuGet packages modifications across all projects

| Package Name        | Current Version | New Version | Description                                      |
|:--------------------|:---------------:|:-----------:|:-------------------------------------------------|
| MSTest.TestAdapter  |     1.4.0       |    4.5.1    | Replace deprecated package version              |
| MSTest.TestFramework|     1.4.0       |    4.5.1    | Replace deprecated package version              |

### Project upgrade details

#### ABFileCopier/ABFileCopier.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0`.

NuGet packages changes:
  - Keep `NCrontab` as a common package reference unless framework-specific compatibility requires a conditional reference.

Other changes:
  - Ensure framework-specific APIs and references compile for all three target frameworks while retaining the existing .NET Framework 4.7.2 target.

#### ABFileCopier.Test/ABFileCopier.Test.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0`.

NuGet packages changes:
  - Update `MSTest.TestAdapter` from `1.4.0` to `4.5.1` because the current version is deprecated.
  - Update `MSTest.TestFramework` from `1.4.0` to `4.5.1` because the current version is deprecated.

Other changes:
  - Verify test SDK and NUnit/MSTest adapter compatibility across each target framework and preserve existing test content copy behavior.

#### ABFileCopierSer/ABFileCopierSer.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `net472` to `net472;netcoreapp3.1;net8.0`.

NuGet packages changes:
  - Keep `AvioBrain.Service` at the existing package version unless validation against the referenced package assets requires otherwise.
  - Split framework-dependent package references into `ItemGroup`s conditioned on `$(TargetFramework)`, following the `ABService` sample: retain .NET Framework service references for `net472`; use `System.ServiceProcess.ServiceController`, `Microsoft.Extensions.Hosting`, `Microsoft.Extensions.Hosting.WindowsServices`, and `System.Configuration.ConfigurationManager` for `netcoreapp3.1` and `net8.0`, with versions matching the corresponding `ABService` sample target (`6.0.0` family for `netcoreapp3.1`, `8.0.x` family for `net8.0`). Keep genuinely common dependencies separate from framework-specific ones.

Feature upgrades:
  - Adapt service startup for `netcoreapp3.1` and `net8.0` to the `ABService` sample's generic-host / Windows-service pattern, including interactive console execution; retain the existing `ServiceBase` startup path for `net472`.
  - Use the `ABService` sample as the implementation reference for service worker initialization and conditional framework behavior.

Other changes:
  - Verify conditional references and service-specific source compile independently for all target frameworks.