# System Patterns

## Containers

The library runs inside whichever process references it. The console app and the unit tests are the two hosts in this repository.

```mermaid
---
title: "C4 Level 2 — Container: Roku.Net solution"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    Tester(["<b>Developer</b><br/>[Person]"]):::external

    subgraph SYS["System: Roku.Net"]
        Console["<b>Console App</b><br/>[Container: .NET 10]<br/>Manual device testing"]:::app
        Tests["<b>Unit Tests</b><br/>[Container: .NET 10, MSTest]<br/>Runs specs on mocks"]:::app
        Lib["<b>RokuRemote.Net</b><br/>[Container: .NET library]<br/>Discovery and control"]:::app
    end

    Roku["<b>Roku Device</b><br/>[Software System: Roku OS]<br/>Accepts ECP commands"]:::external

    Tester -->|"Uses menus [console]"| Console
    Tester -->|"Runs [dotnet test]"| Tests
    Console -->|"Calls [in-process]"| Lib
    Tests -->|"Verifies [in-process]"| Lib
    Lib -->|"Controls [SSDP, HTTP]"| Roku

    subgraph Legend["Legend"]
        direction LR
        L1["App-owned"]:::app
        L2["External / Person"]:::external
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

## Components

```mermaid
---
title: "C4 Level 3 — Component: RokuRemote.Net library"
---
%%{init: {'theme': 'neutral', 'flowchart': {'nodeSpacing': 30, 'rankSpacing': 45, 'wrappingWidth': 160}}}%%
flowchart TD
    subgraph LIB["Container: RokuRemote.Net"]
        Disc["<b>RokuDiscovery</b><br/>[Component: C# class]<br/>Finds Rokus"]:::app
        Remote["<b>RokuRemote</b><br/>[Component: C# class]<br/>Controls one Roku"]:::app
        Wifi["<b>WifiUtils</b><br/>[Component: C# class]<br/>Finds Wi-Fi addresses"]:::app
        Url["<b>UrlUtils</b><br/>[Component: C# class]<br/>Builds ECP URLs"]:::app
        Conv["<b>ConversionUtils</b><br/>[Component: C# class]<br/>Reads XML, encodes keys"]:::app
        Req["<b>RokuRequest</b><br/>[Component: C# class]<br/>Sends HTTP requests"]:::app
    end

    Ssdp["<b>SsdpDeviceLocator</b><br/>[Component: Rssdp package]<br/>Multicast search"]:::external
    Roku["<b>Roku Device</b><br/>[Software System: Roku OS]<br/>Accepts ECP commands"]:::external

    Disc -->|"Creates [in-process]"| Remote
    Disc -->|"Gets addresses [in-process]"| Wifi
    Disc -->|"Searches [in-process]"| Ssdp
    Remote -->|"Gets URLs [in-process]"| Url
    Remote -->|"Converts [in-process]"| Conv
    Remote -->|"Sends [in-process]"| Req
    Req -->|"Calls ECP [HTTP]"| Roku
    Ssdp -.->|"Searches LAN [SSDP]"| Roku

    subgraph Legend["Legend"]
        direction TB
        L1["App-owned"]:::app
        L2["External"]:::external
    end
    Roku ~~~ Legend

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

`RokuDiscovery` also uses `UrlUtils`, `ConversionUtils` and `RokuRequest` to read device info and the app list. Those edges are left out to keep the diagram readable.

| Area | Location | Visibility |
|---|---|---|
| API: `IRokuDiscovery`, `IRokuRemote`, their classes, and result and data types | [Src/Roku.Net](../Src/Roku.Net) | Public |
| HTTP, URL, Wi-Fi and conversion helpers | [Src/Roku.Net/Infrastructure](../Src/Roku.Net/Infrastructure) | Internal |

## Runtime Flows

### Discovery

```mermaid
---
title: "C4 Dynamic — Discover all Rokus"
---
%%{init: {'theme': 'neutral'}}%%
sequenceDiagram
    participant App as Caller [Software System]
    participant Disc as RokuDiscovery [Component]
    participant Ssdp as SsdpDeviceLocator [Component]
    participant Roku as Roku Device [Software System]

    App->>Disc: 1. DiscoverAsync() [in-process]
    Disc->>Disc: 2. Get connected Wi-Fi addresses [in-process]
    loop Each Wi-Fi address, all at once
        Disc->>Ssdp: 3. SearchAsync("roku:ecp") [in-process]
        Ssdp-)Roku: 4. M-SEARCH [SSDP]
        Roku--)Ssdp: 5. Device URL [SSDP]
        Ssdp-->>Disc: 6. Found devices [in-process]
    end
    Disc->>Disc: 7. Remove duplicate URLs [in-process]
    loop Each Roku, one at a time
        Disc->>Roku: 8. GET query/device-info [HTTP]
        Disc->>Roku: 9. GET query/apps [HTTP]
        alt Both return 200
            Disc->>Disc: 10a. Add with its apps [in-process]
        else App list returns 403
            Disc->>Disc: 10b. Add with no apps [in-process]
        else Any other error status, or no response
            Disc->>Disc: 10c. Skip this Roku [in-process]
        end
    end
    Disc-->>App: 11. List of IRokuRemote [in-process]
    Note over App,Roku: Legend — [Component] = in-process class, [Software System] = separate system
```

`DiscoverAsync(IPAddress)` skips steps 2 to 7 and builds the URL from the address and port 8060, so it works over any adapter. It returns null for an error status and throws `HttpRequestException` when there is no response.

### Holding a Key

`KeyDownAsync` stores the key in `_lastKeyPressed` if the Roku accepts it. `KeyUpAsync` releases that stored key, clears it on success, and throws `InvalidOperationException` if there isn't one. Each `RokuRemote` remembers only one key, so a second `KeyDownAsync` replaces the first.

## Design Patterns

- **Factories for testing.** `RokuDiscovery` has a public parameterless constructor for callers. An internal constructor takes a factory that returns one SSDP locator per Wi-Fi address, and an `IRokuRequestFactory`. Tests replace both with mocks. `InternalsVisibleTo` gives the test project and Moq access.
- **One request object per call, one shared client.** Each operation calls `_requestFactory.Create()` and disposes of the response with `using`. Every `RokuRequest` uses the same static `HttpClient`, because a client per request would exhaust the available sockets.
- **One exception for "no answer".** `RokuRequest` turns a timeout into `HttpRequestException`, so callers handle an unreachable Roku and a silent one the same way.
- **Status as data.** Results implement `ICommandResponse` (`IsSuccess`, `StatusCode`, `StatusDescription`). Only HTTP 200 counts as success.
- **All URLs in one place.** `UrlUtils` builds every ECP URL. Queries use GET; commands use POST with no body.
- **Key encoding.** A `CommandKeys` name is sent as is, so enum names must match Roku's key names exactly. A character is sent as `Lit_<char>`, URL-escaped.
- **XML mapping by attribute.** `XmlSerializer` fills the data types from Roku's XML. Fields the Roku doesn't report stay null or at their default value.
- **Documentation on interfaces.** Full XML comments live on the interfaces, and classes use `<inheritdoc/>`.

### Adding an ECP Command

1. Add a URL method to `UrlUtils`.
2. Add the method, with its XML comment, to `IRokuRemote`.
3. Implement it in `RokuRemote`, returning a type that implements `ICommandResponse`.
4. Add success and failure specs to `RokuRemote_specs.cs`.

## 📌 UPDATED: Discovery and HTTP Errors

### BEFORE (last commit, `a500c78`)

```mermaid
---
title: "C4 Level 3 — Component: Discovery (BEFORE)"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    A["<b>RokuDiscovery</b><br/>[Component: C# class]<br/>Matches USN to roku:ecp"]:::deprecated
    B["<b>RokuRequest</b><br/>[Component: C# class]<br/>Throws on error status"]:::deprecated
    C["<b>Roku Device</b><br/>[Software System: Roku OS]<br/>USN: uuid:roku:ecp:serial"]:::external

    A -->|"Reads info [in-process]"| B
    B -->|"Calls ECP [HTTP]"| C

    subgraph Legend["Legend"]
        direction LR
        L1["Replaced"]:::deprecated
        L2["External"]:::external
    end

    classDef deprecated fill:#95A5A6,stroke:#707B7C,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

- Discovery found nothing on a real network. It kept only devices whose USN was exactly `roku:ecp`, but real Rokus append a serial number.
- The operating system picked the network adapter for the search, and could pick a disconnected one.
- `HttpWebRequest` throws on error statuses, so one limited Roku would have made discovery fail for all of them. One unreachable Roku would have done the same.

### AFTER (working tree, not yet committed)

```mermaid
---
title: "C4 Level 3 — Component: Discovery (AFTER)"
---
%%{init: {'theme': 'neutral'}}%%
flowchart TD
    W["<b>WifiUtils</b><br/>[Component: C# class]<br/>Finds Wi-Fi addresses"]:::app
    A["<b>RokuDiscovery</b><br/>[Component: C# class]<br/>Searches for roku:ecp"]:::app
    B["<b>RokuRequest</b><br/>[Component: HttpClient]<br/>Returns error status"]:::app
    C["<b>Roku Device</b><br/>[Software System: Roku OS]<br/>USN: uuid:roku:ecp:serial"]:::external

    A -->|"Gets addresses [in-process]"| W
    A -->|"Reads info [in-process]"| B
    B -->|"Calls ECP [HTTP]"| C

    subgraph Legend["Legend"]
        direction LR
        L1["App-owned"]:::app
        L2["External"]:::external
    end

    classDef app fill:#56B870,stroke:#3D8B50,color:#fff
    classDef external fill:#E8A838,stroke:#B07D20,color:#fff
```

```csharp
// RokuDiscovery: bind each search to a connected Wi-Fi address
WifiUtils.ConnectedAddresses(NetworkInterface.GetAllNetworkInterfaces()).Select(CreateLocator);
```

- The SSDP search asks for the Roku target, so no USN filter is needed.
- Each search is tied to a connected Wi-Fi adapter, so a disconnected one is never used. Wired adapters are ignored.
- `HttpClient` returns error statuses instead of throwing. `HttpRequestException` means only that no complete HTTP response arrived.
- Discovery skips a Roku that can't be reached and keeps the rest.
