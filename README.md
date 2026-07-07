# ScintillaWrapper — C# WinForms Wrapper for the Scintilla Editing Engine

A professional, reusable C# wrapper around the native **Scintilla** editing
engine, plus a full-featured IDE-style demonstration application.

- **Target framework:** .NET Framework 4.8
- **UI stack:** Windows Forms
- **Native engine:** `Scintilla.dll` + `Lexilla.dll` (Scintilla/SciTE 5.x)
  or the legacy combined `SciLexer.dll` (Scintilla 3.x/4.x)

```
ScintillaWrapperSolution
│
├── ScintillaWrapper/          Class library (the wrapper)
│   ├── NativeLoader.cs        DLL discovery/loading, Lexilla CreateLexer
│   ├── NativeMethods.cs       Win32 P/Invoke + SCNotification struct
│   ├── SciMsg.cs              Scintilla message & constant definitions
│   ├── Enums.cs               Public enums (Language, WrapMode, ...)
│   ├── EventArgs.cs           Typed event argument classes
│   ├── EditorTheme.cs         Theme model + Light/Dark/VS/Monokai presets
│   └── ScintillaEditor.*.cs   The control (core, view, markers, indicators,
│                              folding, search, autocomplete, language)
│
├── ScintillaDemo/             WinForms demo application
│   ├── MainForm.cs            IDE-style main window
│   ├── FindReplacePanel.cs    Docked find & replace panel
│   ├── SettingsDialog.cs      Live editor options dialog
│   ├── GoToLineDialog.cs
│   ├── RecentFilesManager.cs
│   ├── Native/                ← put Scintilla.dll + Lexilla.dll here
│   └── Samples/               Example.cs / .cpp / .xml / .json / .sql / .html / .py
│
└── Documentation/
    ├── API.md                 API reference
    ├── Examples.md            Usage examples
    └── Deployment.md          Deployment instructions
```

## 1. Get the native DLLs

Download the 64-bit SciTE bundle:

> https://www.scintilla.org/wscite564.zip

Unzip it and copy **`Scintilla.dll`** and **`Lexilla.dll`** into
`ScintillaDemo/Native/`. The project copies them next to `ScintillaDemo.exe`
automatically at build time.

Alternatives the wrapper also supports:

| Distribution                  | Files needed                     | Notes                              |
|-------------------------------|----------------------------------|------------------------------------|
| SciTE 5.x (wscite\*.zip)      | `Scintilla.dll`, `Lexilla.dll`   | Recommended. Lexers via Lexilla.   |
| Scintilla 3.x/4.x             | `SciLexer.dll`                   | Legacy fallback, lexers built in.  |

**Bitness must match the process.** `wscite564.zip` contains **x64** DLLs, so
`ScintillaDemo.csproj` sets `<PlatformTarget>x64</PlatformTarget>`. If you use
32-bit DLLs, change it to `x86`.

## 2. Build

- Open `ScintillaWrapperSolution.sln` in **Visual Studio 2019 or later**
  (the projects use SDK-style files targeting `net48`), or run:

```
dotnet build ScintillaWrapperSolution.sln -c Release
```

- Output: `ScintillaDemo/bin/Release/net48/ScintillaDemo.exe`
  (with `ScintillaWrapper.dll`, the native DLLs and the `Samples` folder
  beside it).

## 3. Run the demo

The demo opens `Samples/Example.cs` at startup. Explore:

| Area                | Where in the demo                                          |
|---------------------|------------------------------------------------------------|
| File management     | File menu: New/Open/Save/Save As, Encoding, Recent Files    |
| Editing             | Edit menu: undo/redo, clipboard, select all, read-only mode |
| Syntax highlighting | Language menu: C#, C++, XML, JSON, SQL, HTML, Python        |
| Themes              | Themes menu: Light, Dark, Visual Studio, Monokai, Custom    |
| Code folding        | Fold margin clicks; View → Fold All / Expand All            |
| Line numbers        | View → Line Numbers; auto-sizing width                      |
| Markers             | Tools → Markers; click the symbol margin (Ctrl = breakpoint)|
| Indicators          | Tools → Indicators; Simulate Compiler Diagnostics           |
| Search              | Ctrl+F panel: find/replace/replace-all, regex, highlight all|
| Autocompletion      | Type `Console.` in a C# file, or press Ctrl+Space           |
| Call tips           | Type `WriteLine(` / `Show(` / `Pow(` / `print(`             |
| Events              | Bottom event-log panel shows every wrapper event live       |
| Configuration       | Tools → Editor Options (changes apply immediately)          |
| Raw API             | Tools → API Demonstrations                                  |

## 4. Use the wrapper in your own app

```csharp
using ScintillaWrapper;

var editor = new ScintillaEditor { Dock = DockStyle.Fill };
editor.Language = Language.CSharp;
editor.FoldingEnabled = true;
editor.ApplyTheme(EditorTheme.Dark);
editor.Text = File.ReadAllText("Program.cs");
editor.TextChanged += (s, e) => Console.WriteLine("changed");
Controls.Add(editor);
```

See `Documentation/API.md` and `Documentation/Examples.md` for the complete
surface.

## 5. Design notes

- **Direct function calls.** After handle creation the wrapper obtains
  `SCI_GETDIRECTFUNCTION`/`SCI_GETDIRECTPOINTER` and calls the engine through
  a delegate, bypassing the Windows message queue.
- **UTF-8 throughout.** The document code page is set to UTF-8 and all string
  marshalling converts to/from UTF-8, so positions are byte offsets.
- **Thread safety.** Every call is guarded; cross-thread access throws
  `InvalidOperationException` with guidance to use `Invoke`.
- **Resource cleanup.** The native window is owned by the WinForms handle
  lifecycle; `Dispose` is implemented and the loader keeps the module alive
  for the process lifetime (the OS reclaims it at exit).
- **Reserved slots.** Markers 0–3 and indicators 8–11 are pre-configured by
  the wrapper (bookmark/breakpoint/error/warning and
  error/warning/search/custom); markers 25–31 are used by folding; everything
  else is free for your application.
