# Active Context

_Last updated: 2026-12-30_

## Current Focus

Modernizing the library, which had not changed since February 2018. The work is on the `feature/netcore-conversion` branch. It is finished and passing its tests, but **not committed**.

```mermaid
---
title: "C4 Level 3 — Component: Changes waiting to be committed"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    Remote["<b>RokuRemote</b><br/>[Component: C# class]<br/>SearchAsync removed"]:::highlight
    Disc["<b>RokuDiscovery</b><br/>[Component: C# class]<br/>Searches Wi-Fi only"]:::highlight
    Wifi["<b>WifiUtils</b><br/>[Component: C# class]<br/>Finds Wi-Fi addresses"]:::app
    Info["<b>RokuInfo</b><br/>[Component: C# class]<br/>Three new properties"]:::data
    Req["<b>RokuRequest</b><br/>[Component: HttpClient]<br/>New errors and timeout"]:::highlight

    Disc -->|"Gets addresses [in-process]"| Wifi
    Disc -->|"Creates [in-process]"| Remote
    Disc -->|"Fills [XmlSerializer]"| Info
    Disc -->|"Sends [in-process]"| Req
    Remote -->|"Sends [in-process]"| Req

    subgraph Legend["Legend"]
        direction LR
        L1["Breaking change"]:::highlight
        L2["Added"]:::app
        L3["Data, extended"]:::data
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef data fill:#9B6DC6,stroke:#6E4D8C,color:#fff
    classDef highlight fill:#E74C3C,stroke:#C0392B,color:#fff
```

## Uncommitted Changes

- **Projects:** the console app and tests moved from .NET Framework 4.6.1 to `net10.0`, using SDK-style project files. `packages.config` and `App.config` are gone.
- **Discovery:** it now finds real Rokus, includes limited ones, skips unreachable ones and searches only over Wi-Fi. See [systemPatterns.md](systemPatterns.md), "Discovery and HTTP Errors".
- **Web requests:** one shared `HttpClient` with a 10-second timeout replaced `HttpWebRequest`.
- **`RokuInfo`:** added `FriendlyDeviceName`, `EcpSettingMode` and `IsLimited`.
- **Security:** `Rssdp` went from 3.5.8 to 5.0.0.
- **Search removed:** `SearchAsync`, `SearchType` and the search URL builder are gone.
- **Documentation:** all public members have XML comments, and links point to Roku's current site.

Run `git add -A` before committing, so later edits to files that are already staged aren't left out.

### Breaking Changes for Callers

1. `IRokuRemote.SearchAsync` and `SearchType` no longer exist.
2. HTTP errors set `IsSuccess` to false instead of throwing `WebException`. Code that catches the exception to detect a refusal must check `IsSuccess`.
3. An unreachable Roku throws `HttpRequestException` instead of `WebException`, and so does one that takes longer than 10 seconds.
4. `DiscoverAsync()` finds nothing on a computer that isn't connected to Wi-Fi.
5. An app that also uses `Rssdp` directly moves to version 5.

## Next Steps

1. Stage and commit everything on the branch.
2. Raise the version from 0.2.0. 0.3.0 was suggested because of the breaking changes.
3. Merge into `master`.
4. Work through the known issues in [progress.md](progress.md).

## Open Decisions

| Question | Notes |
|---|---|
| Publish to nuget.org? | `RokuRemote.Net` isn't there today. Check Roku's third-party terms first; see [productContext.md](productContext.md) |
| Rename the console project's folder and namespace? | The project file no longer says "NetFramework", but the folder, namespace and assembly still do |
| Keep `RokuInfo.IsSearchEnabled`? | Rokus still report it, but nothing in the library uses it |

## Decisions Made

- **Keep the library on `netstandard2.0`** so .NET Framework apps can still use it.
- **Search only over Wi-Fi.** Searching every connected adapter was considered and turned down. To add Ethernet later, change the filter in `WifiUtils`, its spec and the XML comments.
- **Throw `HttpRequestException`** instead of wrapping it in `WebException`, because it is the modern standard and the library is unreleased.
- **Time out after 10 seconds.** `HttpClient` waits 100 by default, which is too long for a device on the local network.
- **Include limited Rokus** instead of hiding them.
- **Remove search** instead of marking it obsolete, because Roku no longer supports it.
- **Keep `CommandKeys.Search`.** It is the remote's voice-search button, not the removed search command.
