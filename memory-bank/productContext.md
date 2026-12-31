# Product Context

## Why It Exists

ECP is simple, but using it directly means handling multicast discovery, building URLs, parsing XML and interpreting HTTP errors. Roku.Net does that work, so a .NET developer can write:

```csharp
var rokus = await new RokuDiscovery().DiscoverAsync();
await rokus[0].KeypressAsync(CommandKeys.Home);
```

## Who Uses It

```mermaid
---
title: "C4 Level 1 — System Context: Consumers of Roku.Net"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    Modern["<b>Modern .NET App</b><br/>[Software System: .NET]<br/>References the package"]:::external
    Framework["<b>.NET Framework App</b><br/>[Software System: .NET 4.x]<br/>References the package"]:::external
    Lib["<b>Roku.Net</b><br/>[Software System: .NET]<br/>Finds and controls Rokus"]:::app
    Enabled["<b>Roku, enabled</b><br/>[Software System: Roku OS]<br/>Accepts every command"]:::external
    Limited["<b>Roku, limited</b><br/>[Software System: Roku OS]<br/>Refuses some commands"]:::external

    Modern -->|"Calls API [C#]"| Lib
    Framework -->|"Calls API [C#]"| Lib
    Lib -->|"Controls [HTTP]"| Enabled
    Lib -->|"Mostly reads [HTTP]"| Limited

    subgraph Legend["Legend"]
        direction LR
        L1["App-owned"]:::app
        L2["External"]:::external
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

## Limited Rokus

Each Roku has a setting at **Settings > System > Advanced system settings > Control by mobile apps**. When it isn't "Enabled", the Roku refuses some requests. This is the most likely surprise for callers.

| Request | On a limited Roku | Source |
|---|---|---|
| Discovery and device info | Works | Observed |
| Active app | Works | Observed |
| App list | Refused with 403 | Observed |
| Keypress, key down, key up | Refused | Roku documentation (since Roku OS 14.1) |
| App icon | Refused | Roku documentation (since Roku OS 14.1) |
| Launch app | Unknown, not tested | |

"Observed" means seen on real devices running Roku OS 16.0.4.

## Experience Goals

- **Show every Roku.** A limited Roku still appears in the results, flagged with `RokuInfo.IsLimited` and with an empty `Apps` list. Hiding it would look like a discovery failure.
- **Always have a name to show.** `UserDeviceName` is an empty string, not null, on a Roku the user never named. Check it with `string.IsNullOrWhiteSpace`, then fall back to `FriendlyDeviceName`. The `??` operator won't work.
- **Separate "refused" from "unreachable".** A refusal is a normal result with `IsSuccess` set to false. A Roku that is unreachable, or doesn't answer in time, throws `HttpRequestException`. The network scan doesn't throw for it: that Roku is left out and the others are returned.
- **Explain itself in the editor.** Every public type and member has an XML comment, and the comments ship in the package.

## Notes for Callers

- **Wi-Fi only:** `DiscoverAsync()` searches only from the computer's connected Wi-Fi adapters. On a computer using only Ethernet it returns an empty list, with no error. `DiscoverAsync(IPAddress)` works over any connection.
- **Order:** discovery results come back in no particular order, so don't identify a Roku by its position in the list.
- **Snapshots:** `Info` and `Apps` are read once, at discovery. Run discovery again to refresh them.
- **Home screen:** newer Roku software reports the Home screen as an app with type `home`. Older software reports app ID 0 with the text "Roku".
- **Roku's terms:** Roku's documentation says ECP commands "may not be sent from 3rd-party platforms (for example, mobile applications)". Review this before publishing the package or an app that uses it.
