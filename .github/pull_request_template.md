## Summary

<!-- What does this change, and why? -->

Fixes #

## Testing

Tested on: <!-- Windows version, number of monitors -->

- [ ] Starts, and the tray icon appears
- [ ] Tray click, Ctrl+Alt+B, Esc and double-click all toggle blackout as expected
- [ ] Works on every monitor, including after a monitor is added, removed or resized
- [ ] Keep awake mode works, and the PC doesn't sleep while blacked out
- [ ] Start with Windows toggles correctly
- [ ] Exit removes the tray icon and releases keep-awake

## Checklist

- [ ] Still builds with `build.cmd` (C# 5, no new dependencies)
- [ ] Added a line under `## [Unreleased]` in CHANGELOG.md
- [ ] Updated the README if behavior or controls changed
