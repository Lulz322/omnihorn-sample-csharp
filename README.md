# Stopwatch (C# / WinForms)

A small sample app for demonstrating uploads and updates.

| Folder | What it is |
|---|---|
| `src\` | Source code |
| `VERSION` | The version CI builds and uploads |
| `Release\<version>\` | Made by `build.bat`, not stored in git. `1.0.0` is what users install first (blue header) |
| | `2.0.0` is the update (green header, adds a Lap button) |
| `build\` | Temporary build files. Never upload these. |

Each Release folder is complete: users install nothing else (64-bit Windows 10 or 11).

## Compile

```bat
build.bat
build.bat 3.0.0
```

The first command rebuilds 1.0.0 and 2.0.0. The second builds any version you name.
Major version 3 has a purple header, 4 and higher an orange one.
From PowerShell, type `.\build.bat`.

Needs: .NET 8 SDK.
The paths are at the top of `build.bat`. To use other locations, set those
environment variables before running it.

## How the Release folder is made

`dotnet publish --self-contained` puts the .NET runtime in the folder.

The same by hand, for version 3.0.0:

```bat
dotnet publish src\Stopwatch.csproj -c Release -r win-x64 --self-contained true --artifacts-path build -p:Version=3.0.0 -p:DebugType=none -o Release\3.0.0
del Release\3.0.0\createdump.exe
```

## Record an upload and an update

1. Run `build.bat`, then upload the folder `Release\1.0.0` and make that build live on a channel.
2. In the installer design, set the file to start to `Stopwatch.exe`.
3. Download the installer, install, and show the blue app. Close it.
4. Upload `Release\2.0.0` and make it live on the same channel.
5. Open the installer again. It updates, and the app is now green with a Lap button.

To show a change made on camera, edit `src\Program.cs`, run `build.bat 3.0.0`, and upload
`Release\3.0.0`.

## Release with Omnihorn (GitHub Actions)

[`.github/workflows/release.yml`](.github/workflows/release.yml) has three jobs:

1. **Prepare** reads the version from [`VERSION`](VERSION).
2. **Build** compiles the app on `windows-latest` (with the same `build.bat`) and keeps the
   folder as a workflow artifact for 7 days.
3. **Deploy** uploads that folder to Omnihorn with
   [`Ivorn-Technologies/upload-build`](https://github.com/Ivorn-Technologies/upload-build).

A push to any branch runs all three; a pull request stops after Build. Changes
to `*.md` and `LICENSE` do not start a run.

### One-time setup

1. In Omnihorn, create an app and, in its installer design, set the file to
   start to `Stopwatch.exe`.
2. On the app's **CI/CD** tab, create an API key and copy it (`nk_...`).
3. Store it in this repository:

   ```
   gh secret set OMNIHORN_API_KEY -R Lulz322/omnihorn-sample-csharp
   ```

Until the secret exists, Deploy is skipped with a warning and the run stays green.

### Ship an update

1. Change [`VERSION`](VERSION) (for example to `2.0.0`), commit and push.
2. The build appears in the app's Builds. Every channel that follows the
   pushed branch (channel page, **Follow a branch**, e.g. `main`) gets it at once.
3. To put it on one particular channel instead, run the workflow by hand
   (**Actions → Release → Run workflow**) and fill in **channel**, or add
   `channel: <name>` to the Upload step.

Pushing the same files again uploads nothing: Omnihorn skips identical builds.
