# ScintillaWrapper — API Reference

All public types live in the `ScintillaWrapper` namespace.
Positions are **byte offsets** in the UTF-8 document; lines are **zero-based**.

---

## Class `ScintillaEditor : Control`

The editor control. Create it, add it to a form, done.

### Document / text

| Member | Description |
|---|---|
| `string Text { get; set; }` | Whole document text. |
| `int TextLength { get; }` | Document length in bytes. |
| `int LineCount { get; }` | Number of lines. |
| `string GetTextRange(int position, int length)` | Text of a byte range. |
| `string GetLineText(int line)` | Text of one line (includes EOL). |
| `void InsertText(int position, string text)` | Inserts text (`-1` = caret). |
| `void AppendText(string text)` | Appends without moving the caret. |
| `void DeleteRange(int position, int length)` | Deletes a byte range. |
| `void ClearAll()` | Empties the document. |
| `string GetWordAt(int position)` | Word surrounding a position. |
| `int LineFromPosition(int position)` / `int PositionFromLine(int line)` | Conversions. |
| `EolMode EolMode { get; set; }` | CRLF / CR / LF. |
| `void ConvertEols(EolMode mode)` | Rewrites all line endings. |
| `bool ReadOnly { get; set; }` | Blocks modification when true. |

### Caret / selection / navigation

| Member | Description |
|---|---|
| `int CaretPosition { get; set; }` | Caret byte position. |
| `int CurrentLine { get; }` | Line containing the caret. |
| `int CurrentColumn { get; }` | Column of the caret (tab-expanded). |
| `int SelectionStart / SelectionEnd { get; set; }` | Selection anchors. |
| `string SelectedText { get; }` | Selected text. |
| `void SetSelection(int anchor, int caret)` | Sets the selection. |
| `void SelectAll()` | Selects everything. |
| `void GoToLine(int line)` | Moves the caret and scrolls into view. |
| `void GoToPosition(int position)` | Same for a byte position. |
| `void ScrollToCaret()` | Ensures the caret is visible. |

### Undo / clipboard / save point

| Member | Description |
|---|---|
| `bool CanUndo / CanRedo { get; }` | State queries. |
| `void Undo() / Redo()` | Undo system. |
| `void EmptyUndoBuffer()` | Clears history. |
| `IDisposable BeginUndoAction()` | Groups edits into one undo step (`using`). |
| `void Cut() / Copy() / Paste() / DeleteSelection()` | Clipboard. |
| `bool IsModified { get; }` | Changed since the last save point. |
| `void SetSavePoint()` | Declare "document saved here". |

### Appearance / view (partial `View`)

| Member | Description |
|---|---|
| `bool ShowLineNumbers { get; set; }` | Line-number margin (auto-width). |
| `void UpdateLineNumberMargin()` | Recomputes the margin width. |
| `bool ShowIndentationGuides { get; set; }` | Indent guides. |
| `bool HighlightCurrentLine { get; set; }` | Caret-line background. |
| `WrapMode WrapMode { get; set; }` | None / Word / Char / Whitespace. |
| `WhitespaceMode WhitespaceVisibility { get; set; }` | Whitespace dots. |
| `int TabWidth { get; set; }` / `bool UseTabs { get; set; }` | Indentation. |
| `void SetEditorFont(string name, int sizePoints)` | Editor font. |
| `string EditorFontName { get; }` / `int EditorFontSize { get; }` | Current font. |
| `int Zoom { get; set; }` + `ZoomIn/ZoomOut/ZoomReset()` | Zoom in points. |

### Language & styling (partial `Language`)

| Member | Description |
|---|---|
| `Language Language { get; set; }` | None, CSharp, Cpp, Xml, Json, Sql, Html, Python. |
| `void ApplyTheme(EditorTheme theme)` | Applies a colour theme. |
| `EditorTheme CurrentTheme { get; }` | Currently applied theme. |
| `void SetKeywords(int list, string words)` | Raw keyword-list access. |
| `void SetLexerProperty(string name, string value)` | Raw lexer property. |
| `void Restyle()` | Forces full re-lex. |

### Markers (partial `Markers`)

`MarkerKind`: `Bookmark` (0), `Breakpoint` (1), `Error` (2), `Warning` (3).

| Member | Description |
|---|---|
| `void DefineMarker(int number, MarkerSymbol symbol, Color fore, Color back)` | Customize/define a marker slot. |
| `void AddMarker(int line, MarkerKind kind)` | Adds a marker. |
| `void RemoveMarker(int line, MarkerKind kind)` | Removes. |
| `bool ToggleMarker(int line, MarkerKind kind)` | Toggles; returns new state. |
| `bool HasMarker(int line, MarkerKind kind)` | Query. |
| `void ClearMarkers(MarkerKind kind)` / `void ClearAllMarkers()` | Bulk removal. |
| `int FindNextMarker(int startLine, MarkerKind kind)` | Next marked line or −1. |
| `int FindPreviousMarker(int startLine, MarkerKind kind)` | Previous or −1. |
| `IEnumerable<int> GetMarkedLines(MarkerKind kind)` | All marked lines. |

### Indicators (partial `Indicators`)

`IndicatorKind`: `ErrorSquiggle` (8), `WarningSquiggle` (9),
`SearchHighlight` (10), `CustomHighlight` (11).

| Member | Description |
|---|---|
| `void DefineIndicator(int number, IndicatorStyle style, Color color, int alpha, bool drawUnder)` | Configure a slot. |
| `void FillIndicator(IndicatorKind kind, int position, int length)` | Apply to a range. |
| `void ClearIndicator(IndicatorKind kind, int position, int length)` | Remove from a range. |
| `void ClearIndicatorAll(IndicatorKind kind)` | Remove everywhere. |
| `bool HasIndicatorAt(IndicatorKind kind, int position)` | Query. |
| `int HighlightAllOccurrences(string text, SearchFlags flags)` | Search-highlight helper; returns match count. |

### Folding (partial `Folding`)

| Member | Description |
|---|---|
| `bool FoldingEnabled { get; set; }` | Shows/hides the fold margin. |
| `void FoldAll() / ExpandAll()` | Whole document. |
| `void ToggleFold(int line)` | Toggle one fold header. |
| `void FoldCurrent() / ExpandCurrent()` | Fold at the caret. |
| `bool IsFoldHeader(int line)` / `bool IsFoldExpanded(int line)` | Queries. |

### Search (partial `Search`)

`SearchFlags`: `None`, `WholeWord`, `MatchCase`, `WordStart`, `Regex`, `Posix`
(combine with `|`).

| Member | Description |
|---|---|
| `SearchMatch? Find(string text, int start, SearchFlags flags, bool wrap)` | Forward search. |
| `SearchMatch? FindPrevious(string text, int start, SearchFlags, bool wrap)` | Backward search. |
| `bool FindNextAndSelect(...)` / `bool FindPreviousAndSelect(...)` | Search + select + scroll. |
| `IEnumerable<SearchMatch> FindAll(string text, SearchFlags flags)` | All matches (lazy). |
| `bool ReplaceNext(string search, string replacement, SearchFlags)` | Replace selection & find next. |
| `int ReplaceAll(string search, string replacement, SearchFlags)` | Replace all in a single undo step. |

`SearchMatch` exposes `Position`, `Length`, `End`.
With `SearchFlags.Regex`, `\1`–`\9` in the replacement reference tagged groups.

### Autocompletion & call tips (partial `AutoComplete`)

| Member | Description |
|---|---|
| `List<string> AutoCompleteWords { get; }` | Default word list. |
| `void ShowCompletion()` | Popup filtered by the fragment before the caret. |
| `void ShowCompletion(IEnumerable<string> items, int lengthEntered)` | Explicit list. |
| `void CancelCompletion()` / `bool IsCompletionActive` / `void AcceptCompletion()` | Control. |
| `string GetWordFragmentBeforeCaret()` | Identifier fragment left of caret. |
| `void ShowCallTip(int position, string text)` / `void ShowCallTip(string text)` | Signature popup. |
| `void SetCallTipHighlight(int start, int end)` | Bold a range in the tip. |
| `void CancelCallTip()` / `bool IsCallTipActive` | Control. |

### Brace matching

| Member | Description |
|---|---|
| `bool BraceMatching { get; set; }` | Highlights matching/unmatched braces at the caret (default on). |

### Events

| Event | Args | Fired when |
|---|---|---|
| `TextChanged` | `EventArgs` | Text changed (standard override). |
| `Modified` | `ModifiedEventArgs` (`Position`, `Length`, `LinesAdded`, `IsInsert`, `Text`) | Text inserted/deleted. |
| `CharacterAdded` | `CharAddedEventArgs` (`Character`) | User typed a character. |
| `CaretMoved` | `CaretMovedEventArgs` (`Position`, `Line`, `Column`) | Caret moved. |
| `SelectionChanged` | `SelectionChangedEventArgs` (`SelectionStart`, `SelectionEnd`, `SelectionLength`) | Selection changed. |
| `SavePointReached` / `SavePointLeft` | `EventArgs` | Modified state flipped. |
| `FoldChanged` | `FoldChangedEventArgs` (`Line`, `LevelNow`, `LevelPrev`) | Fold structure changed. |
| `MarginClicked` | `MarginClickedEventArgs` (`Margin`, `Line`, `Position`, `Modifiers`) | A sensitive margin was clicked. |
| `AutoCompleteSelected` | `AutoCompleteSelectedEventArgs` (`Text`, `Position`) | Completion accepted. |
| `ZoomChanged` | `ZoomChangedEventArgs` (`Zoom`) | Zoom level changed. |
| `DwellStart` / `DwellEnd` | `DwellEventArgs` (`Position`, `X`, `Y`) | Mouse hovered / moved again. |

### Constants

`ScintillaEditor.LineNumberMarginIndex` (0),
`SymbolMarginIndex` (1), `FoldMarginIndex` (2).

### Low-level escape hatch

`IntPtr DirectMessage(int message, IntPtr wParam, IntPtr lParam)` sends any raw
`SCI_*` message for the rare cases the typed API doesn't cover.

---

## Class `EditorTheme`

Plain data object with base editor colours and a syntax palette.
Static presets: `EditorTheme.Light`, `.Dark`, `.VisualStudio`, `.Monokai`.
`Clone()` copies a theme so you can tweak it.

## Class `NativeLoader` (namespace `ScintillaWrapper.Interop`)

| Member | Description |
|---|---|
| `static string CustomSearchPath { get; set; }` | Optional extra directory searched first. Set **before** creating any editor. |
| `static void EnsureLoaded()` | Loads the native engine now; throws `ScintillaLoadException` with a detailed message if not found. |
| `static bool HasLexilla / IsLegacySciLexer { get; }` | Which distribution was found. |
| `static string LoadedScintillaPath / LoadedLexillaPath { get; }` | Full paths of the loaded DLLs. |

Search order: `CustomSearchPath` → app directory → `x64`/`x86` subdirectory →
`Native` subdirectory. In each location `Scintilla.dll`(+`Lexilla.dll`) is
preferred, then `SciLexer.dll`.

## Exceptions

- `ScintillaLoadException` — native DLLs not found / wrong bitness.
- `InvalidOperationException` — the editor was called from a non-UI thread,
  or a message was sent before the handle exists.
- `ArgumentOutOfRangeException` / `ArgumentNullException` — argument
  validation on public members.
