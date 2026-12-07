# Blackout

[![Build](https://github.com/TheScootyBooty/blackout/actions/workflows/build.yml/badge.svg)](https://github.com/TheScootyBooty/blackout/actions/workflows/build.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/TheScootyBooty/blackout?include_prereleases)](https://github.com/TheScootyBooty/blackout/releases)

A Windows tray app that blacks out every monitor and keeps the PC awake while it's on. Use it for long downloads, renders or overnight jobs when you want dark screens but no sleep.

<!-- Add docs/screenshot.png (tray icon and right-click menu), then uncomment:
![Blackout tray menu](docs/screenshot.png)
-->

> **Heads-up: Blackout adds itself to Start with Windows the first time it runs.** It writes a `Blackout` value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`. Untick **Start with Windows** in the tray menu to remove it; it stays off after that. See [Start with Windows](#start-with-windows).

> **Status: 0.1.0, not yet tested on a real Windows PC.** It compiles cleanly, but try it on all your monitors before trusting it with a long job. Reports are welcome in [Issues](https://github.com/TheScootyBooty/blackout/issues).

## Requirements

- Windows 10 or 11
- .NET Framework 4.x, which is built into Windows. Nothing to install.

## Download

1. Download `Blackout.exe` and `Blackout.exe.sha256` from the [latest release](https://github.com/TheScootyBooty/blackout/releases/latest).
2. Optional: check the download. In PowerShell, run `Get-FileHash .\Blackout.exe -Algorithm SHA256` and compare the hash with the one in the `.sha256` file.
3. Double-click `Blackout.exe`.

The exe is not code-signed, so Windows SmartScreen may say "Windows protected your PC". Click **More info**, then **Run anyway**. If you'd rather not, build it yourself (below); a locally built exe usually doesn't trigger the warning.

## Build from source

1. Clone or download this repo.
2. Double-click `build.cmd`. It uses the C# compiler that ships with Windows (`%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`) and prints `Built Blackout.exe` when it succeeds.
3. Double-click `Blackout.exe`.

To rebuild after changing the code, quit Blackout from its tray menu first, because Windows locks the exe while it's running.

## Usage

A small monitor icon appears in the tray. It may be hidden under the `^` overflow arrow; drag it onto the taskbar to keep it visible. Only one copy runs at a time.

| Action | What it does |
| --- | --- |
| Left-click the tray icon | Toggle blackout on all monitors |
| Ctrl+Alt+B (anywhere) | Toggle blackout |
| Esc, or double-click the black screen | Turn blackout off |
| Right-click > Keep awake (screens stay visible) | Keep the PC awake without blacking out |
| Right-click > Start with Windows | Launch Blackout at login |
| Right-click > Exit | Turn everything off and quit |

Tray icon: a grey dot means off, a green dot means blacked out, and a yellow ring means keep-awake only.

## Start with Windows

The **Start with Windows** menu item adds or removes the value `Blackout` under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, pointing at the exe.

On first launch Blackout turns this on automatically and records that it did so in `HKCU\Software\Blackout\StartupInitialized`. If you turn startup off later, it stays off.

To remove every trace, untick Start with Windows, exit Blackout, delete the exe, and delete the `HKCU\Software\Blackout` key in Registry Editor.

## How it works

- **Black screens:** one borderless, always-on-top black window per monitor (`Screen.AllScreens`), kept out of Alt+Tab. The mouse pointer is hidden while it's over a black screen. If a monitor is added, removed or resized while blacked out, the windows are rebuilt to match.
- **Keeping awake:** while blacked out or in keep-awake mode, it calls `SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED)` and repeats the call every 30 seconds. This is the same mechanism a video player uses. It's released when you toggle off or exit.
- **Hotkey:** Ctrl+Alt+B is registered with `RegisterHotKey` on a hidden window.
- **Single file:** the whole app is `Blackout.cs`, written in C# 5 so the compiler built into Windows can build it.

## Known limitations

- **Restarts:** it blocks idle sleep and the display timeout. It does not block a forced Windows Update restart, a shutdown or sleep you start yourself, or the power button. For overnight jobs, set Active Hours or pause updates.
- **Monitors stay on:** the screens show black but stay powered, so an LCD may show a faint backlight glow.
- **Things can appear on top:** the Start menu, Windows notifications and other always-on-top windows can show over the black screen.
- **Input:** while blacked out, clicks and typing go to the black screen, not to the apps underneath.
- **Esc needs focus:** Esc only works after you've clicked one of the black screens. The tray icon and Ctrl+Alt+B always work. If another app already owns Ctrl+Alt+B, Blackout shows a one-time warning and the hotkey is off.
- **Closing or crashing:** if Blackout exits for any reason, keep-awake stops and normal sleep settings take over again.

## Contributing

Bug reports and pull requests are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for how to build and test, and [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) for community guidelines. Changes are listed in [CHANGELOG.md](CHANGELOG.md).

## Security

Please don't report security problems in public issues. See [SECURITY.md](SECURITY.md).

## License

[MIT](LICENSE)
