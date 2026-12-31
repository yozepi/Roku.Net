# Progress

_Last updated: 2026-12-30_

## Status

The library works and is unreleased, at version 0.2.0. All 4 tests pass, and no project has a known vulnerable package. The current work is not committed; see [activeContext.md](activeContext.md).

## What Works

| Feature | Unit tested | Tried on real Rokus |
|---|---|---|
| Discover all Rokus | Yes | Yes, over Wi-Fi, with enabled and limited devices |
| Connect by IP address | Only when unreachable | Not recorded |
| Device info and app list | Yes | Yes |
| Active app | Yes | Yes, but before the move to `HttpClient` |
| App icons | Yes | Not recorded |
| Keypress, key down, key up | Yes | Not recorded |
| Launch app | Yes | Not recorded |

"Not recorded" means there is no record of a test since the modernization. The Rokus used for testing run Roku OS 16.0.4.

A .NET Framework 4.8 build of the console app found Rokus, but that was also before the move to `HttpClient`. It hasn't been repeated.

## Known Issues

### Library

- **No sign that Wi-Fi is missing.** Without a connected Wi-Fi adapter, `DiscoverAsync()` returns an empty list, which looks the same as having no Rokus.
- **Discovery is sequential.** Rokus are queried one at a time, so one that stops responding can hold up the rest until its request times out.
- **Version numbers disagree.** `FileVersion` is 1.2.0.0, but `Version` and `AssemblyVersion` are 0.2.0.
- **Leftover variable.** `RokuRemote.GetAppIconAsync` builds a `uri` that it never uses.

### Console App

- **An unreachable Roku crashes the app.** Nothing catches `HttpRequestException`, so entering the wrong IP address or losing a Roku mid-session ends the program.
- **Saving icons can crash.** `SaveAppIcons` checks for a null icon, but `GetAppIconAsync` never returns null. If the Roku refuses, `ContentType` is null and the app throws `NullReferenceException`. It should check `IsSuccess`.
- **Icon file names aren't cleaned.** An app name containing a character such as `:` or `/` isn't a valid Windows file name.

## What's Left

- Tests for `DiscoverAsync(IPAddress)` when the Roku answers, with success or an error status
- A repeat of the .NET Framework check, and a check of commands on a real Roku
- A real README, which is currently only a title, and a package readme
- A CI build
- Possible additions: cancellation, an adjustable timeout, and newer ECP queries such as `query/media-player`

## History

| Date | Milestone |
|---|---|
| 2017-12-18 | Initial commit (`4756bbf`) |
| 2018-02-12 | Library, console app and unit tests (`a500c78`) |
| 2026-12-30 | Modernization on `feature/netcore-conversion`, not committed |
| 2026-12-30 | Memory bank created |
| 2026-12-30 | Move to `HttpClient`, and Wi-Fi-only discovery, on the same branch |
