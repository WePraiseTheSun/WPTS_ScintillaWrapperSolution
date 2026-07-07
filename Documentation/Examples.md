# ScintillaWrapper — Usage Examples

## 1. Minimal editor

```csharp
using ScintillaWrapper;

public class EditorForm : Form
{
    public EditorForm()
    {
        var editor = new ScintillaEditor { Dock = DockStyle.Fill };
        Controls.Add(editor);
        editor.Text = "Hello, Scintilla!";
    }
}
```

## 2. C# editor with dark theme, folding and line numbers

```csharp
var editor = new ScintillaEditor
{
    Dock = DockStyle.Fill,
    Language = Language.CSharp,
    FoldingEnabled = true,
    ShowLineNumbers = true,          // on by default
    ShowIndentationGuides = true,
    HighlightCurrentLine = true
};
editor.ApplyTheme(EditorTheme.Dark);
editor.SetEditorFont("Cascadia Code", 11);
```

## 3. Loading and saving files

```csharp
// Load with BOM-based encoding detection
Encoding encoding;
using (var reader = new StreamReader(path, Encoding.Default, true))
{
    editor.Text = reader.ReadToEnd();
    encoding = reader.CurrentEncoding;
}
editor.SetSavePoint();                        // "clean" state

// Save
File.WriteAllText(path, editor.Text, encoding);
editor.SetSavePoint();

// Dirty check
bool hasUnsavedChanges = editor.IsModified;
```

## 4. Reacting to events

```csharp
editor.CaretMoved += (s, e) =>
    statusLabel.Text = $"Ln {e.Line + 1}, Col {e.Column + 1}";

editor.Modified += (s, e) =>
{
    if (e.IsInsert)
        Console.WriteLine($"Inserted {e.Length} bytes at {e.Position}");
};

editor.SavePointLeft    += (s, e) => Text = "*" + Text.TrimStart('*');
editor.SavePointReached += (s, e) => Text = Text.TrimStart('*');
```

## 5. Search and replace

```csharp
// Find next occurrence (wraps around) and select it
editor.FindNextAndSelect("TODO", SearchFlags.MatchCase);

// Count all matches
int count = editor.FindAll("value", SearchFlags.WholeWord).Count();

// Regex replace-all, one undo step; \1 references the tagged group
int replaced = editor.ReplaceAll(@"Console\.Write\((.+)\)",
                                 @"Log.Info(\1)",
                                 SearchFlags.Regex);

// Highlight all occurrences visually
editor.HighlightAllOccurrences("editor", SearchFlags.WholeWord);
```

## 6. Markers: bookmarks, breakpoints, diagnostics

```csharp
// Bookmark the current line and iterate later
editor.ToggleMarker(editor.CurrentLine, MarkerKind.Bookmark);
foreach (int line in editor.GetMarkedLines(MarkerKind.Bookmark))
    Console.WriteLine($"bookmark on line {line + 1}");

// Navigate
int next = editor.FindNextMarker(editor.CurrentLine + 1, MarkerKind.Bookmark);
if (next >= 0) editor.GoToLine(next);

// Show a compiler error on line 12 with a squiggle under columns 4–9
editor.AddMarker(12, MarkerKind.Error);
int pos = editor.PositionFromLine(12) + 4;
editor.FillIndicator(IndicatorKind.ErrorSquiggle, pos, 5);
```

## 7. Autocompletion and call tips

```csharp
// Word list used by ShowCompletion()
editor.AutoCompleteWords.AddRange(new[] { "alpha", "beta", "gamma" });

editor.CharacterAdded += (s, e) =>
{
    // Trigger member completion after '.'
    if (e.Character == '.')
        editor.ShowCompletion(new[] { "Length", "ToUpper()", "Trim()" }, 0);

    // Trigger completion after 2 typed letters
    else if (char.IsLetter(e.Character) &&
             editor.GetWordFragmentBeforeCaret().Length == 2)
        editor.ShowCompletion();

    // Show a signature after '('
    else if (e.Character == '(')
        editor.ShowCallTip("Add(int a, int b)\nAdds two integers.");
};
```

## 8. Grouped edits (single undo step)

```csharp
using (editor.BeginUndoAction())
{
    editor.InsertText(editor.SelectionEnd, "\r\n// end");
    editor.InsertText(editor.SelectionStart, "// begin\r\n");
}
// One Ctrl+Z reverts both inserts
```

## 9. Custom theme

```csharp
var theme = EditorTheme.Dark.Clone();
theme.Name         = "Midnight";
theme.DefaultBack  = Color.FromArgb(10, 15, 30);
theme.Keyword      = Color.Orange;
theme.String       = Color.LightGreen;
editor.ApplyTheme(theme);
```

## 10. Custom markers and indicators

```csharp
// Define your own marker in a free slot (4–24)
const int MyMarker = 5;
editor.DefineMarker(MyMarker, MarkerSymbol.Arrow, Color.White, Color.SeaGreen);
editor.AddMarker(editor.CurrentLine, MyMarker);

// Define your own indicator in a free slot (12–31)
const int MyIndicator = 12;
editor.DefineIndicator(MyIndicator, IndicatorStyle.Dots, Color.Purple);
editor.FillIndicator(MyIndicator, 0, 25);
```

## 11. Multi-threaded producer feeding the editor

```csharp
Task.Run(() =>
{
    string result = RunLongAnalysis();
    // The wrapper enforces UI-thread affinity — marshal explicitly:
    editor.Invoke((Action)(() => editor.AppendText(result)));
});
```

## 12. Raw messages (escape hatch)

```csharp
using ScintillaWrapper.Interop;

// Anything the typed API doesn't expose:
editor.DirectMessage(SciMsg.SCI_SETCARETWIDTH, (IntPtr)3, IntPtr.Zero);
```

## 13. Shipping the native DLLs from a custom folder

```csharp
// Before the first editor is created (e.g. first line of Main):
NativeLoader.CustomSearchPath = Path.Combine(AppContext.BaseDirectory, "engine");
NativeLoader.EnsureLoaded();   // optional fail-fast with a clear error message
```
