# Project Brief: Roku.Net

Roku.Net is a .NET library for discovering and controlling Roku devices on the local network. It wraps Roku's [External Control Protocol (ECP)](https://developer.roku.com/dev/docs/external-control-api), a small HTTP API that every Roku exposes on port 8060.

| | |
|---|---|
| Package and assembly | `RokuRemote.Net` |
| Namespace | `yozepi.Roku` |
| Repository | [yozepi/Roku.Net](https://github.com/yozepi/Roku.Net) |
| License | MIT |

## System Context

```mermaid
---
title: "C4 Level 1 — System Context: Roku.Net"
---
%%{init: {'theme': 'neutral'}}%%
flowchart LR
    Dev(["<b>.NET Developer</b><br/>[Person]"]):::external
    Lib["<b>Roku.Net</b><br/>[Software System: .NET]<br/>Finds and controls Rokus"]:::app
    Roku["<b>Roku Device</b><br/>[Software System: Roku OS]<br/>Runs apps, accepts ECP"]:::external

    Dev -->|"Calls API [C#]"| Lib
    Lib -.->|"Searches LAN [SSDP]"| Roku
    Lib -->|"Queries, controls [HTTP]"| Roku

    subgraph Legend["Legend"]
        direction LR
        L1["App-owned"]:::app
        L2["External / Person"]:::external
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

## Core Requirements

1. Find every Roku on the local network over Wi-Fi, or connect to one at a known IP address.
2. Report each Roku's device information and installed apps.
3. Send remote-control keys: press, hold and release, using named keys or typed characters.
4. Launch an app, report the active app, and fetch app icons.
5. Tell the caller when a Roku refuses a request, without throwing an exception.

## Scope

**In scope:** Roku devices only, reached over the local network.

**Out of scope:**

- Other brands of TV or streaming device
- Control from outside the local network
- ECP search, which Roku removed in Roku OS 12.0
- ECP developer-mode commands, such as `query/sgnodes` and `query/chanperf`

## Solution Contents

The solution is [Src/RokuRemote.Net.sln](../Src/RokuRemote.Net.sln).

| Project | Folder | Purpose |
|---|---|---|
| `RokuRemote.Net` | [Src/Roku.Net](../Src/Roku.Net) | The library, and the only thing that ships |
| `RokuRemote.Net.ConsoleTests` | [Src/Roku.Net.ConsoleTests.NetFramework](../Src/Roku.Net.ConsoleTests.NetFramework) | Interactive console app for trying the library against real Rokus |
| `RokuRemote.Net.Tests.Unit` | [Src/Roku.Net.Tests.Unit](../Src/Roku.Net.Tests.Unit) | Automated unit tests |

## Memory Bank Map

| File | Read it for |
|---|---|
| [productContext.md](productContext.md) | Why the library exists and how it should behave for callers |
| [systemPatterns.md](systemPatterns.md) | Architecture, runtime flows and design patterns |
| [techContext.md](techContext.md) | Frameworks, packages, commands and constraints |
| [activeContext.md](activeContext.md) | Work in progress, open decisions and next steps |
| [progress.md](progress.md) | What works, known issues and history |
