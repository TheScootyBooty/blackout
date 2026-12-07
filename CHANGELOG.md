# Changelog

All notable changes to Blackout are listed here.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-12-07

First public release. Not yet tested on a real Windows PC.

### Added

- Black out every monitor with one borderless, always-on-top black window per screen.
- Keep the PC and displays awake while blacked out, using `SetThreadExecutionState`, refreshed every 30 seconds.
- Keep-awake-only mode that keeps screens visible.
- Toggle by left-clicking the tray icon or with the global hotkey Ctrl+Alt+B.
- Turn off with Esc or a double-click on a black screen.
- Hide the mouse pointer over black screens.
- Rebuild the black windows when monitors are added, removed or resized.
- Start with Windows option, turned on automatically on first run and remembered if turned off.
- Single-instance check.
- Tray icons drawn in code: grey (off), green (blacked out), yellow ring (keep-awake only).
- Build script that uses the C# compiler built into Windows.

[Unreleased]: https://github.com/TheScootyBooty/blackout/compare/v0.1.0...HEAD
[0.1.0]: https://github.com/TheScootyBooty/blackout/releases/tag/v0.1.0
