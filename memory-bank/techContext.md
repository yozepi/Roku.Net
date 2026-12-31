# Tech Context

## Technology Stack

```mermaid
---
title: "C4 Level 2 — Container: Technology stack"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    Console["<b>Console App</b><br/>[Container: net10.0]<br/>Manual device testing"]:::app
    Tests["<b>Unit Tests</b><br/>[Container: net10.0]<br/>Automated specs"]:::app
    Lib["<b>RokuRemote.Net</b><br/>[Container: netstandard2.0]<br/>Discovery and control"]:::app
    TestPkgs["<b>Test Packages</b><br/>[Software System: NuGet]<br/>MSTest, NSpec, Moq"]:::external
    Rssdp["<b>Rssdp</b><br/>[Software System: NuGet]<br/>SSDP discovery"]:::external

    Console -->|"References [project]"| Lib
    Tests -->|"References [project]"| Lib
    Tests -->|"References [NuGet]"| TestPkgs
    Lib -->|"References [NuGet]"| Rssdp

    subgraph Legend["Legend"]
        direction LR
        L1["App-owned"]:::app
        L2["Third-party"]:::external
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

### Why the Targets Differ

The library targets `netstandard2.0` so both .NET Framework and modern .NET apps can use it. The console app and tests target `net10.0` because `netstandard2.0` is only an API specification and can't run programs.

### Packages

| Package | Version | Project | Notes |
|---|---|---|---|
| Rssdp | 5.0.0 | Library | Don't go below 5.0.0: 3.5.8 and 4.0.4 pull in vulnerable packages |
| NETStandard.Library | 2.0.1 | Library | |
| Microsoft.NET.Test.Sdk | 17.14.1 | Tests | |
| MSTest.TestAdapter, MSTest.TestFramework | 3.10.4 | Tests | Test runner |
| NSpec | 3.1.0 | Tests | Spec style |
| FluentAssertions | 4.19.4 | Tests | Old `.Should().Be()` API |
| Moq | 4.20.72 | Tests | |

## Runtime Environment

```mermaid
---
title: "C4 Deployment — Roku.Net on a local network"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    subgraph HOST["Deployment Node: Computer on the LAN"]
        subgraph PROC["Deployment Node: .NET process"]
            App["<b>Consumer App</b><br/>[Container: .NET]<br/>Uses the library"]:::external
            Lib["<b>RokuRemote.Net</b><br/>[Container: NuGet package]<br/>Discovery and control"]:::app
        end
    end

    subgraph DEVICE["Deployment Node: Roku player or TV"]
        Ecp["<b>ECP Service</b><br/>[Container: Roku OS]<br/>Listens on port 8060"]:::external
    end

    App -->|"Calls API [in-process]"| Lib
    Lib -.->|"Wi-Fi multicast [UDP 1900]"| Ecp
    Lib -->|"Commands [HTTP 8060]"| Ecp

    subgraph Legend["Legend"]
        direction LR
        L1["App-owned"]:::app
        L2["External"]:::external
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

SSDP uses the multicast address 239.255.255.250, and the library sends it only from connected Wi-Fi adapters. If the computer isn't on Wi-Fi, or multicast is blocked between it and the Roku, use `DiscoverAsync(IPAddress)` instead.

## Development

Requires the .NET 10 SDK. Run these from `Src`:

```powershell
dotnet build RokuRemote.Net.sln
dotnet test RokuRemote.Net.sln
dotnet run --project Roku.Net.ConsoleTests.NetFramework
dotnet list RokuRemote.Net.sln package --vulnerable --include-transitive
```

The console app talks to real Rokus, so its commands change what is on the screen. Connect the computer to Wi-Fi first, or choose option 0 and enter a Roku's IP address.

### Build Settings

- `GeneratePackageOnBuild`: every library build creates the NuGet package.
- `GenerateDocumentationFile`: XML comments ship in the package, and the compiler warns about any public member without one.
- `GenerateAssemblyInfo` is off in the console and test projects, which keep a hand-written `AssemblyInfo.cs`.

There is no CI pipeline.

### Tests

- Specs use NSpec syntax (`it`, `context`, `before`, `actAsync`) inside MSTest classes that inherit from `nSpecTestHarness`.
- Each spec class has **one** `[TestMethod]` that runs all its specs. The test count is therefore the number of spec classes, not the number of behaviors checked.
- `TestData` holds sample Roku responses as embedded resources. Load them with `TestHelper.BuildRokuResponse("Apps.xml")`.
- `RokuRequest_specs` makes real requests to a loopback `TcpListener` that sends scripted replies. The other specs use mocks, so no test needs a Roku or Wi-Fi.

## Constraints

- **Fixed timeout:** every HTTP request gives up after 10 seconds. Callers can't change this.
- **No cancellation:** the public API takes no `CancellationToken`.
- **No configuration or logging:** the library reads no settings and writes no logs.
- **Unencrypted:** ECP is plain HTTP with no authentication.
