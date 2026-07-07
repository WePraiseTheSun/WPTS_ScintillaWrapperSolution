# ScintillaWrapper — Deployment Guide

What you must ship, where the files go, and how to verify a clean machine.

## Files to deploy

| File | Required | Notes |
|---|---|---|
| `YourApp.exe` | ✔ | Your application. |
| `ScintillaWrapper.dll` | ✔ | The managed wrapper. |
| `Scintilla.dll` | ✔* | Native editing engine (Scintilla 5.x). |
| `Lexilla.dll` | ✔* | Native lexers (Scintilla 5.x). |
| `SciLexer.dll` | ✔* | *Alternative*: legacy 3.x/4.x single DLL instead of the two above. |
| `ScintillaWrapper.xml` | optional | IntelliSense docs, dev-time only. |

\* Ship either `Scintilla.dll` + `Lexilla.dll` **or** `SciLexer.dll`.

## Placement

The loader searches, in order:

1. `NativeLoader.CustomSearchPath` (if your code sets it)
2. The application base directory (next to the .exe) — **recommended**
3. An `x64` or `x86` subdirectory (matching the process bitness)
4. A `Native` subdirectory

Recommended layout:

```
C:\Program Files\YourApp\
    YourApp.exe
    ScintillaWrapper.dll
    Scintilla.dll
    Lexilla.dll
```

Or, if you ship both bitnesses with an AnyCPU executable:

```
C:\Program Files\YourApp\
    YourApp.exe
    ScintillaWrapper.dll
    x64\Scintilla.dll
    x64\Lexilla.dll
    x86\Scintilla.dll
    x86\Lexilla.dll
```

## Bitness

The native DLL bitness **must equal the process bitness**:

- `PlatformTarget=x64` → 64-bit DLLs (this is what `wscite564.zip` contains).
- `PlatformTarget=x86` → 32-bit DLLs (`wscite32_564.zip`).
- AnyCPU: use the `x64`/`x86` subdirectory layout above; the loader picks the
  right one at runtime based on `Environment.Is64BitProcess`.

A bitness mismatch produces Win32 error 193 (`%1 is not a valid Win32
application`); the loader reports this clearly in `ScintillaLoadException`.

## Prerequisites on the target machine

- **Windows 7 SP1 or later** (Scintilla 5.x requires Vista+; the wrapper
  targets .NET Framework 4.8 which requires Win7 SP1+).
- **.NET Framework 4.8** — preinstalled on Windows 10 1903+ and Windows 11;
  otherwise install the Microsoft .NET Framework 4.8 runtime.
- No Visual C++ redistributable is normally needed: official Scintilla
  release DLLs are built statically. If you compile Scintilla yourself with
  `/MD`, ship the matching VC++ redistributable.
- No registration, no COM, no GAC, no admin rights: plain file copy
  (xcopy deployment) is sufficient.

## Verification checklist (clean machine)

1. Copy the deployment folder to the target machine.
2. Run the app. If the engine is missing/mismatched you get a message box
   from `ScintillaLoadException` listing every path that was probed.
3. In the demo, `Help → About` shows the full path of the loaded
   `Scintilla.dll`/`Lexilla.dll` — confirm they come from your folder.
4. Open `Samples/Example.cs` and confirm colours appear (lexers working)
   and the fold margin shows +/− boxes (Lexilla folding working).

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| `ScintillaLoadException` at startup | DLLs not found — check placement section above. |
| Error mentions "error 193" | Bitness mismatch — swap x86/x64 DLLs or change `PlatformTarget`. |
| Editor shows text but no colours | `Lexilla.dll` missing (engine loads, lexers don't). Ship it next to `Scintilla.dll`. |
| Crash on Windows XP | Not supported: both .NET 4.8 and Scintilla 5.x require newer Windows. |
| `InvalidOperationException: accessed from a thread…` | Your code touched the editor off the UI thread — wrap with `Invoke`. |
