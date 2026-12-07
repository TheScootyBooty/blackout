# Contributing to Blackout

Thanks for helping. Blackout is small on purpose, so most changes are quick to review.

## Ground rules

- **C# 5 only.** `build.cmd` uses the `csc.exe` that ships with Windows (.NET Framework 4), which only understands C# 5. Don't use string interpolation (`$"..."`), `nameof`, expression-bodied members (`=>`), `?.`, tuples, pattern matching or other newer syntax. CI fails if the code doesn't build this way.
- **One file.** The whole app lives in `Blackout.cs` so anyone can read and build it without a project file. Keep it that way unless there's a strong reason.
- **No dependencies.** Only the .NET Framework assemblies already referenced in `build.cmd`.
- **Disclose surprising behavior.** Anything that touches system settings (registry, startup, power) must be described in the README.

## Build

1. Quit Blackout if it's running (Windows locks the exe).
2. Double-click `build.cmd`, or run it from a terminal.
3. Run `Blackout.exe`.

## Manual test checklist

There are no automated tests. Before opening a pull request, check what your change could affect:

- [ ] Starts, and the tray icon appears.
- [ ] Starting a second copy shows "Blackout is already running".
- [ ] Left-click on the tray icon blacks out every monitor, and again turns it off.
- [ ] Ctrl+Alt+B toggles blackout.
- [ ] Esc (after clicking a black screen) and double-click both turn blackout off.
- [ ] The mouse pointer hides over black screens and comes back afterwards.
- [ ] Plugging in, unplugging or changing the resolution of a monitor while blacked out rebuilds the black windows.
- [ ] Keep awake mode shows the yellow ring and the screens stay visible.
- [ ] The PC doesn't sleep or turn off the displays while blacked out or in keep-awake mode (test with a short sleep timeout).
- [ ] Start with Windows toggles the `Blackout` value under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.
- [ ] Exit removes the tray icon and normal sleep settings take over again.

Say in the pull request which Windows version and how many monitors you tested on.

## Pull requests

1. Fork the repo and create a branch from `main`.
2. Keep each pull request to one change.
3. Add a line under `## [Unreleased]` in [CHANGELOG.md](CHANGELOG.md).
4. Update the README if behavior or controls change.
5. Open the pull request and fill in the template. CI must pass.

## Reporting bugs and ideas

Use the issue templates. For security problems, follow [SECURITY.md](SECURITY.md) instead of opening a public issue.

By contributing, you agree that your contributions are licensed under the [MIT License](LICENSE), and that you'll follow the [Code of Conduct](CODE_OF_CONDUCT.md).
