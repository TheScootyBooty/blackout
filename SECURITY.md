# Security policy

## Supported versions

Only the latest release gets fixes.

| Version | Supported |
| --- | --- |
| Latest release | Yes |
| Older releases | No |

## Reporting a vulnerability

Please don't open a public issue. Report it privately through GitHub instead:

1. Go to the repo's **Security** tab.
2. Click **Report a vulnerability**.
3. Describe the problem, how to reproduce it, and which version you tested.

You should get a reply within 7 days. Once a fix is released, the report can be made public, with credit to you if you'd like.

## Scope

Blackout is a local tray app with no network access. The areas most worth a look are:

- The `Blackout` value it writes under `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`, and the `HKCU\Software\Blackout` key.
- The global hotkey (Ctrl+Alt+B) registered with `RegisterHotKey`.
- The power request made with `SetThreadExecutionState`.
- The release binaries and how they're built.

## Verifying a download

Release binaries are built by GitHub Actions from the tagged commit and are not code-signed. Each release includes `Blackout.exe.sha256`. To check a download, run this in PowerShell and compare the hash with the file:

```powershell
Get-FileHash .\Blackout.exe -Algorithm SHA256
```

For full assurance, read `Blackout.cs` and build it yourself with `build.cmd`.
