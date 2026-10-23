# .NET 8.0 Upgrade Report

## Project target framework modifications

| Project name             | Old Target Framework | New Target Framework             | Commits                 |
|:-------------------------|:--------------------:|:--------------------------------:|:------------------------|
| ABFileCopier             | net472               | net472;netcoreapp3.1;net8.0       | 45c6149                 |
| ABFileCopier.Test        | net472               | net472;netcoreapp3.1;net8.0       | 238daf7                 |
| ABFileCopierSer          | net472               | net472;netcoreapp3.1;net8.0       | 45c6149                 |

## NuGet Packages

| Package Name                                      | Old Version | New Version                                      | Commit Id               |
|:--------------------------------------------------|:-----------:|:------------------------------------------------:|:------------------------|
| Microsoft.Extensions.Hosting                     |             | 6.0.0 (netcoreapp3.1); 8.0.1 (net8.0)            | 45c6149                 |
| Microsoft.Extensions.Hosting.WindowsServices      |             | 6.0.0 (netcoreapp3.1); 8.0.1 (net8.0)            | 45c6149                 |
| MSTest.TestAdapter                                | 1.4.0       | 4.5.1                                            | 0d7c3ff                |
| MSTest.TestFramework                              | 1.4.0       | 4.5.1                                            | b3cd5ff                |
| System.Configuration.ConfigurationManager         |             | 6.0.0 (netcoreapp3.1); 8.0.0 (net8.0); 10.0.13 (test project) | 45c6149, 0d7c3ff |
| System.ServiceProcess.ServiceController            |             | 6.0.0 (netcoreapp3.1); 8.0.1 (net8.0)            | 45c6149                 |

## All commits

| Commit ID | Description                                      |
|:----------|:-------------------------------------------------|
| 45c6149   | Commit upgrade plan and multi-target service/library changes |
| 238daf7   | Expand target frameworks in ABFileCopier.Test.csproj |
| 0d7c3ff   | Update ABFileCopier.Test.csproj test dependencies |
| b3cd5ff   | Update MSTest.TestFramework to 4.5.1 in ABFileCopier.Test.csproj |

## Project feature upgrades

### ABFileCopierSer

- Added target-conditioned package references for `net472`, `netcoreapp3.1`, and `net8.0`, following the supplied `ABService` solution's dependency layout.
- Retained the .NET Framework `ServiceBase` startup path and used the generic host, Windows service integration, and interactive console execution for .NET Core 3.1 and .NET 8.
- Added framework-conditional `ServiceWorker` behavior using `AB.Service.ABServiceBase` and `ABServiceManager` for modern targets, preserving the framework-specific initialization path.

## Validation

- The .NET SDK and global.json checks succeeded; no global.json was present.
- Project upgrade validation succeeded for all three projects.
- The solution build succeeded.
- The test-project discovery step returned no test projects, so automated test execution was not performed.

## Next steps

- Consider running the test suite explicitly in an environment that recognizes the NUnit/MSTest tests.
- .NET Core 3.1 is out of support; consider a future removal or replacement of that target framework.

## Usage telemetry

- Model input/output token counts: unavailable in this session's telemetry.
- Upgrade execution cost: unavailable in this session's telemetry.