using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ScintillaWrapper;

namespace ScintillaDemo
{
    /// <summary>
    /// IDE-style demonstration window exercising every feature of the
    /// ScintillaWrapper library: file management, editing, syntax
    /// highlighting, themes, folding, markers, indicators, search,
    /// autocompletion, call tips, events and live configuration.
    /// </summary>
    public class MainForm : Form
    {
        // --- Core controls -----------------------------------------------------
        private readonly ScintillaEditor _editor = new ScintillaEditor();
        private readonly FindReplacePanel _findPanel = new FindReplacePanel();
        private readonly TextBox _eventLog = new TextBox();
        private readonly SplitContainer _split = new SplitContainer();

        private MenuStrip _menu;
        private ToolStrip _toolbar;
        private StatusStrip _status;
        private ToolStripStatusLabel _statusPosition;
        private ToolStripStatusLabel _statusEncoding;
        private ToolStripStatusLabel _statusLanguage;
        private ToolStripStatusLabel _statusModified;

        private ToolStripMenuItem _recentMenu;
        private ToolStripMenuItem _encodingMenu;
        private ToolStripMenuItem _languageMenu;
        private ToolStripMenuItem _themeMenu;
        private ToolStripMenuItem _eventLogMenuItem;

        // --- Document state ------------------------------------------------------
        private string _currentFilePath;
        private Encoding _currentEncoding = new UTF8Encoding(false);
        private readonly RecentFilesManager _recentFiles = new RecentFilesManager();
        private bool _suppressEventLog;

        private const string FileFilter =
            "All supported|*.txt;*.cs;*.cpp;*.h;*.hpp;*.xml;*.json;*.html;*.htm;*.sql;*.py|" +
            "Text files (*.txt)|*.txt|C# files (*.cs)|*.cs|C++ files (*.cpp;*.h)|*.cpp;*.h;*.hpp|" +
            "XML files (*.xml)|*.xml|JSON files (*.json)|*.json|HTML files (*.html)|*.html;*.htm|" +
            "SQL files (*.sql)|*.sql|Python files (*.py)|*.py|All files (*.*)|*.*";

        public MainForm()
        {
            Text = "Scintilla Wrapper Demo";
            ClientSize = new Size(1100, 720);
            StartPosition = FormStartPosition.CenterScreen;

            BuildMenu();
            BuildToolbar();
            BuildStatusBar();
            BuildLayout();
            WireEditorEvents();
            ConfigureAutoComplete();
            RefreshRecentFilesMenu();
            _recentFiles.Changed += (s, e) => RefreshRecentFilesMenu();

            NewDocument();
            LoadStartupSample();
        }

        // ====================================================================
        //  UI construction
        // ====================================================================

        private void BuildLayout()
        {
            _editor.Dock = DockStyle.Fill;
            _editor.FoldingEnabled = true;
            _editor.ShowIndentationGuides = true;

            _eventLog.Multiline = true;
            _eventLog.ReadOnly = true;
            _eventLog.ScrollBars = ScrollBars.Vertical;
            _eventLog.Font = new Font("Consolas", 9f);
            _eventLog.Dock = DockStyle.Fill;
            _eventLog.BackColor = Color.FromArgb(250, 250, 250);

            _split.Orientation = Orientation.Horizontal;
            _split.Dock = DockStyle.Fill;
            _split.Panel1.Controls.Add(_editor);
            _split.Panel2.Controls.Add(_eventLog);
            _split.Panel2Collapsed = false;
            // SplitterDistance is only valid once the container has its real
            // size, so set it on Load.
            Load += (s, e) =>
            {
                int distance = Math.Max(_split.Panel1MinSize,
                                        _split.Height - Math.Max(150, _split.Height / 4));
                if (distance > 0 && distance < _split.Height)
                    _split.SplitterDistance = distance;
            };

            _findPanel.Visible = false;
            _findPanel.Attach(_editor);
            _findPanel.CloseRequested += (s, e) =>
            {
                _findPanel.Visible = false;
                _editor.ClearIndicatorAll(IndicatorKind.SearchHighlight);
                _editor.Focus();
            };

            Controls.Add(_split);
            Controls.Add(_findPanel);
            Controls.Add(_toolbar);
            Controls.Add(_menu);
            Controls.Add(_status);
            MainMenuStrip = _menu;
        }

        private void BuildMenu()
        {
            _menu = new MenuStrip();

            // ------------------------------------------------ File
            var file = new ToolStripMenuItem("&File");
            file.DropDownItems.Add(MenuItem("&New", Keys.Control | Keys.N, (s, e) => NewDocumentInteractive()));
            file.DropDownItems.Add(MenuItem("&Open...", Keys.Control | Keys.O, (s, e) => OpenFileInteractive()));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(MenuItem("&Save", Keys.Control | Keys.S, (s, e) => SaveFile()));
            file.DropDownItems.Add(MenuItem("Save &As...", Keys.Control | Keys.Shift | Keys.S, (s, e) => SaveFileAs()));
            file.DropDownItems.Add(new ToolStripSeparator());

            _encodingMenu = new ToolStripMenuItem("&Encoding");
            AddEncodingItem("UTF-8", new UTF8Encoding(false));
            AddEncodingItem("UTF-8 with BOM", new UTF8Encoding(true));
            AddEncodingItem("UTF-16 LE", new UnicodeEncoding(false, true));
            AddEncodingItem("ANSI (system default)", Encoding.Default);
            file.DropDownItems.Add(_encodingMenu);

            _recentMenu = new ToolStripMenuItem("Recent &Files");
            file.DropDownItems.Add(_recentMenu);

            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(MenuItem("E&xit", Keys.Alt | Keys.F4, (s, e) => Close()));

            // ------------------------------------------------ Edit
            var edit = new ToolStripMenuItem("&Edit");
            edit.DropDownItems.Add(MenuItem("&Undo", Keys.Control | Keys.Z, (s, e) => _editor.Undo()));
            edit.DropDownItems.Add(MenuItem("&Redo", Keys.Control | Keys.Y, (s, e) => _editor.Redo()));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(MenuItem("Cu&t", Keys.Control | Keys.X, (s, e) => _editor.Cut()));
            edit.DropDownItems.Add(MenuItem("&Copy", Keys.Control | Keys.C, (s, e) => _editor.Copy()));
            edit.DropDownItems.Add(MenuItem("&Paste", Keys.Control | Keys.V, (s, e) => _editor.Paste()));
            edit.DropDownItems.Add(MenuItem("&Delete", Keys.None, (s, e) => _editor.DeleteSelection()));
            edit.DropDownItems.Add(MenuItem("Select &All", Keys.Control | Keys.A, (s, e) => _editor.SelectAll()));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(MenuItem("&Find && Replace...", Keys.Control | Keys.F, (s, e) => ShowFindPanel()));
            edit.DropDownItems.Add(MenuItem("&Go To Line...", Keys.Control | Keys.G, (s, e) => ShowGoToLine()));
            edit.DropDownItems.Add(new ToolStripSeparator());
            var readOnlyItem = new ToolStripMenuItem("Read-&Only Mode") { CheckOnClick = true };
            readOnlyItem.CheckedChanged += (s, e) =>
            {
                _editor.ReadOnly = readOnlyItem.Checked;
                UpdateStatus();
            };
            edit.DropDownItems.Add(readOnlyItem);

            // ------------------------------------------------ View
            var view = new ToolStripMenuItem("&View");
            var lineNumbers = new ToolStripMenuItem("&Line Numbers") { Checked = true, CheckOnClick = true };
            lineNumbers.CheckedChanged += (s, e) => _editor.ShowLineNumbers = lineNumbers.Checked;
            var whitespace = new ToolStripMenuItem("Show &Whitespace") { CheckOnClick = true };
            whitespace.CheckedChanged += (s, e) =>
                _editor.WhitespaceVisibility = whitespace.Checked
                    ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible;
            var wrap = new ToolStripMenuItem("Word W&rap") { CheckOnClick = true };
            wrap.CheckedChanged += (s, e) =>
                _editor.WrapMode = wrap.Checked ? WrapMode.Word : WrapMode.None;
            view.DropDownItems.Add(lineNumbers);
            view.DropDownItems.Add(whitespace);
            view.DropDownItems.Add(wrap);
            view.DropDownItems.Add(new ToolStripSeparator());
            view.DropDownItems.Add(MenuItem("&Fold All", Keys.Control | Keys.Shift | Keys.OemMinus, (s, e) => _editor.FoldAll()));
            view.DropDownItems.Add(MenuItem("&Expand All", Keys.Control | Keys.Shift | Keys.Oemplus, (s, e) => _editor.ExpandAll()));
            view.DropDownItems.Add(MenuItem("Toggle Fold at &Caret", Keys.None, (s, e) => _editor.ToggleFold(_editor.CurrentLine)));
            view.DropDownItems.Add(new ToolStripSeparator());
            view.DropDownItems.Add(MenuItem("Zoom &In", Keys.Control | Keys.Oemplus, (s, e) => _editor.ZoomIn()));
            view.DropDownItems.Add(MenuItem("Zoom &Out", Keys.Control | Keys.OemMinus, (s, e) => _editor.ZoomOut()));
            view.DropDownItems.Add(MenuItem("&Reset Zoom", Keys.Control | Keys.D0, (s, e) => _editor.ZoomReset()));
            view.DropDownItems.Add(new ToolStripSeparator());
            _eventLogMenuItem = new ToolStripMenuItem("Event &Log Panel") { Checked = true, CheckOnClick = true };
            _eventLogMenuItem.CheckedChanged += (s, e) => _split.Panel2Collapsed = !_eventLogMenuItem.Checked;
            view.DropDownItems.Add(_eventLogMenuItem);

            // ------------------------------------------------ Language
            _languageMenu = new ToolStripMenuItem("&Language");
            foreach (Language lang in new[]
            {
                Language.None, Language.CSharp, Language.Cpp, Language.Xml,
                Language.Json, Language.Sql, Language.Html, Language.Python
            })
            {
                var item = new ToolStripMenuItem(LanguageDisplayName(lang)) { Tag = lang };
                item.Click += (s, e) => SetLanguage((Language)((ToolStripMenuItem)s).Tag);
                _languageMenu.DropDownItems.Add(item);
            }

            // ------------------------------------------------ Themes
            _themeMenu = new ToolStripMenuItem("&Themes");
            AddThemeItem("Light", () => EditorTheme.Light);
            AddThemeItem("Dark", () => EditorTheme.Dark);
            AddThemeItem("Visual Studio", () => EditorTheme.VisualStudio);
            AddThemeItem("Monokai", () => EditorTheme.Monokai);
            AddThemeItem("Custom (solarized-ish)", BuildCustomTheme);

            // ------------------------------------------------ Tools
            var tools = new ToolStripMenuItem("&Tools");
            tools.DropDownItems.Add(MenuItem("Editor &Options...", Keys.None, (s, e) =>
            {
                using (var dlg = new SettingsDialog(_editor))
                    dlg.ShowDialog(this);
            }));
            tools.DropDownItems.Add(new ToolStripSeparator());

            var markers = new ToolStripMenuItem("&Markers");
            markers.DropDownItems.Add(MenuItem("Toggle &Bookmark", Keys.Control | Keys.F2,
                (s, e) => _editor.ToggleMarker(_editor.CurrentLine, MarkerKind.Bookmark)));
            markers.DropDownItems.Add(MenuItem("&Next Bookmark", Keys.F2, (s, e) => GoToNextBookmark()));
            markers.DropDownItems.Add(MenuItem("Toggle Break&point", Keys.F9,
                (s, e) => _editor.ToggleMarker(_editor.CurrentLine, MarkerKind.Breakpoint)));
            markers.DropDownItems.Add(MenuItem("Mark Line as &Error", Keys.None,
                (s, e) => _editor.AddMarker(_editor.CurrentLine, MarkerKind.Error)));
            markers.DropDownItems.Add(MenuItem("Mark Line as &Warning", Keys.None,
                (s, e) => _editor.AddMarker(_editor.CurrentLine, MarkerKind.Warning)));
            markers.DropDownItems.Add(MenuItem("&Clear All Markers", Keys.None,
                (s, e) => _editor.ClearAllMarkers()));
            tools.DropDownItems.Add(markers);

            var indicators = new ToolStripMenuItem("&Indicators");
            indicators.DropDownItems.Add(MenuItem("&Error Underline on Selection", Keys.None,
                (s, e) => ApplyIndicatorToSelection(IndicatorKind.ErrorSquiggle)));
            indicators.DropDownItems.Add(MenuItem("&Warning Underline on Selection", Keys.None,
                (s, e) => ApplyIndicatorToSelection(IndicatorKind.WarningSquiggle)));
            indicators.DropDownItems.Add(MenuItem("&Custom Highlight on Selection", Keys.None,
                (s, e) => ApplyIndicatorToSelection(IndicatorKind.CustomHighlight)));
            indicators.DropDownItems.Add(MenuItem("Highlight &Word Under Caret Everywhere", Keys.Control | Keys.Shift | Keys.H,
                (s, e) => HighlightWordUnderCaret()));
            indicators.DropDownItems.Add(MenuItem("Clea&r All Indicators", Keys.None, (s, e) =>
            {
                foreach (IndicatorKind k in Enum.GetValues(typeof(IndicatorKind)))
                    _editor.ClearIndicatorAll(k);
            }));
            tools.DropDownItems.Add(indicators);

            var api = new ToolStripMenuItem("&API Demonstrations");
            api.DropDownItems.Add(MenuItem("Insert Comment at Caret  —  editor.InsertText(...)", Keys.None, (s, e) =>
                _editor.InsertText(_editor.CaretPosition, "// inserted by the wrapper API\r\n")));
            api.DropDownItems.Add(MenuItem("Go To Line 100  —  editor.GoToLine(99)", Keys.None,
                (s, e) => _editor.GoToLine(99)));
            api.DropDownItems.Add(MenuItem("Show Completion  —  editor.ShowCompletion()", Keys.Control | Keys.Space,
                (s, e) => _editor.ShowCompletion()));
            api.DropDownItems.Add(MenuItem("Show Call Tip  —  editor.ShowCallTip(...)", Keys.Control | Keys.Shift | Keys.Space,
                (s, e) => _editor.ShowCallTip("MessageBox.Show(\n    string text,\n    string caption\n)")));
            api.DropDownItems.Add(MenuItem("Wrap Selection in #region (single undo)", Keys.None,
                (s, e) => WrapSelectionInRegion()));
            api.DropDownItems.Add(MenuItem("Simulate Compiler Diagnostics", Keys.None,
                (s, e) => SimulateDiagnostics()));
            tools.DropDownItems.Add(api);

            // ------------------------------------------------ Help
            var help = new ToolStripMenuItem("&Help");
            help.DropDownItems.Add(MenuItem("&About...", Keys.None, (s, e) => ShowAbout()));

            _menu.Items.AddRange(new ToolStripItem[]
                { file, edit, view, _languageMenu, _themeMenu, tools, help });
        }

        private void BuildToolbar()
        {
            _toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
            _toolbar.Items.Add(ToolButton("New", (s, e) => NewDocumentInteractive()));
            _toolbar.Items.Add(ToolButton("Open", (s, e) => OpenFileInteractive()));
            _toolbar.Items.Add(ToolButton("Save", (s, e) => SaveFile()));
            _toolbar.Items.Add(new ToolStripSeparator());
            _toolbar.Items.Add(ToolButton("Undo", (s, e) => _editor.Undo()));
            _toolbar.Items.Add(ToolButton("Redo", (s, e) => _editor.Redo()));
            _toolbar.Items.Add(new ToolStripSeparator());
            _toolbar.Items.Add(ToolButton("Find", (s, e) => ShowFindPanel()));
            _toolbar.Items.Add(ToolButton("Fold All", (s, e) => _editor.FoldAll()));
            _toolbar.Items.Add(ToolButton("Expand All", (s, e) => _editor.ExpandAll()));
            _toolbar.Items.Add(new ToolStripSeparator());
            _toolbar.Items.Add(ToolButton("Bookmark", (s, e) =>
                _editor.ToggleMarker(_editor.CurrentLine, MarkerKind.Bookmark)));
        }

        private void BuildStatusBar()
        {
            _status = new StatusStrip();
            _statusPosition = new ToolStripStatusLabel("Ln 1, Col 1") { AutoSize = true };
            _statusModified = new ToolStripStatusLabel("") { AutoSize = true };
            var spring = new ToolStripStatusLabel { Spring = true };
            _statusEncoding = new ToolStripStatusLabel("UTF-8");
            _statusLanguage = new ToolStripStatusLabel("Plain Text");
            _status.Items.AddRange(new ToolStripItem[]
                { _statusPosition, _statusModified, spring, _statusEncoding, _statusLanguage });
        }

        private static ToolStripMenuItem MenuItem(string text, Keys shortcut, EventHandler onClick)
        {
            var item = new ToolStripMenuItem(text);
            if (shortcut != Keys.None) item.ShortcutKeys = shortcut;
            item.Click += onClick;
            return item;
        }

        private static ToolStripButton ToolButton(string text, EventHandler onClick)
        {
            var b = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text };
            b.Click += onClick;
            return b;
        }

        private void AddEncodingItem(string caption, Encoding encoding)
        {
            var item = new ToolStripMenuItem(caption) { Tag = encoding };
            item.Click += (s, e) =>
            {
                _currentEncoding = (Encoding)((ToolStripMenuItem)s).Tag;
                UpdateEncodingChecks();
                UpdateStatus();
                Log("Encoding changed to " + caption + " (applies on next save).");
            };
            _encodingMenu.DropDownItems.Add(item);
        }

        private void AddThemeItem(string caption, Func<EditorTheme> factory)
        {
            var item = new ToolStripMenuItem(caption) { Tag = factory };
            item.Click += (s, e) =>
            {
                var f = (Func<EditorTheme>)((ToolStripMenuItem)s).Tag;
                _editor.ApplyTheme(f());
                foreach (ToolStripMenuItem other in _themeMenu.DropDownItems)
                    other.Checked = ReferenceEquals(other, s);
                Log("Theme applied: " + caption);
            };
            _themeMenu.DropDownItems.Add(item);
        }

        private static EditorTheme BuildCustomTheme()
        {
            // Demonstrates building a custom theme from scratch / from a base.
            var t = EditorTheme.Dark.Clone();
            t.Name = "Custom";
            t.DefaultBack = Color.FromArgb(0, 43, 54);
            t.DefaultFore = Color.FromArgb(131, 148, 150);
            t.CaretLineBack = Color.FromArgb(7, 54, 66);
            t.LineNumberBack = Color.FromArgb(7, 54, 66);
            t.LineNumberFore = Color.FromArgb(88, 110, 117);
            t.FoldMarginBack = Color.FromArgb(7, 54, 66);
            t.Keyword = Color.FromArgb(133, 153, 0);
            t.Keyword2 = Color.FromArgb(42, 161, 152);
            t.String = Color.FromArgb(42, 161, 152);
            t.Comment = Color.FromArgb(88, 110, 117);
            t.Number = Color.FromArgb(211, 54, 130);
            t.TypeName = Color.FromArgb(181, 137, 0);
            return t;
        }

        // ====================================================================
        //  Editor events → log + status bar
        // ====================================================================

        private void WireEditorEvents()
        {
            _editor.TextChanged += (s, e) => UpdateStatus();
            _editor.CaretMoved += (s, e) =>
            {
                _statusPosition.Text = string.Format("Ln {0}, Col {1}", e.Line + 1, e.Column + 1);
                Log(string.Format("CaretMoved      → Ln {0}, Col {1} (pos {2})",
                    e.Line + 1, e.Column + 1, e.Position));
            };
            _editor.SelectionChanged += (s, e) =>
                Log(string.Format("SelectionChanged → {0}..{1} ({2} chars)",
                    e.SelectionStart, e.SelectionEnd, e.SelectionLength));
            _editor.CharacterAdded += Editor_CharacterAdded;
            _editor.Modified += (s, e) =>
                Log(string.Format("Modified        → {0} {1} byte(s) at {2}{3}",
                    e.IsInsert ? "insert" : "delete", e.Length, e.Position,
                    e.LinesAdded != 0 ? ", lines " + e.LinesAdded.ToString("+0;-0") : ""));
            _editor.FoldChanged += (s, e) =>
                Log(string.Format("FoldChanged     → line {0}, level {1:X} → {2:X}",
                    e.Line + 1, e.LevelPrev, e.LevelNow));
            _editor.MarginClicked += Editor_MarginClicked;
            _editor.SavePointReached += (s, e) => { UpdateStatus(); Log("SavePointReached (document unmodified)"); };
            _editor.SavePointLeft += (s, e) => { UpdateStatus(); Log("SavePointLeft (document modified)"); };
            _editor.AutoCompleteSelected += (s, e) =>
                Log("AutoCompleteSelected → \"" + e.Text + "\"");
            _editor.ZoomChanged += (s, e) => Log("ZoomChanged     → " + e.Zoom);
        }

        private void Editor_MarginClicked(object sender, MarginClickedEventArgs e)
        {
            Log(string.Format("MarginClicked   → margin {0}, line {1}", e.Margin, e.Line + 1));

            // Clicking the symbol margin toggles a bookmark (Ctrl+click → breakpoint).
            if (e.Margin == ScintillaEditor.SymbolMarginIndex)
            {
                const int SCMOD_CTRL = 2;
                var kind = (e.Modifiers & SCMOD_CTRL) != 0 ? MarkerKind.Breakpoint : MarkerKind.Bookmark;
                _editor.ToggleMarker(e.Line, kind);
            }
        }

        private void Log(string message)
        {
            if (_suppressEventLog || _eventLog.IsDisposed) return;
            const int maxChars = 200000;
            if (_eventLog.TextLength > maxChars)
                _eventLog.Clear();
            _eventLog.AppendText(DateTime.Now.ToString("HH:mm:ss.fff") + "  " + message + Environment.NewLine);
        }

        private void UpdateStatus()
        {
            _statusModified.Text = _editor.ReadOnly ? "[read-only]" : (_editor.IsModified ? "●" : "");
            _statusEncoding.Text = EncodingDisplayName(_currentEncoding);
            _statusLanguage.Text = LanguageDisplayName(_editor.Language);
            Text = (_editor.IsModified ? "*" : "") +
                   (Path.GetFileName(_currentFilePath) ?? "Untitled") +
                   " — Scintilla Wrapper Demo";
        }

        // ====================================================================
        //  Autocompletion + call tips
        // ====================================================================

        private static readonly Dictionary<string, string[]> MemberLists =
            new Dictionary<string, string[]>(StringComparer.Ordinal)
        {
            { "Console", new[] { "BackgroundColor", "Beep()", "Clear()", "ForegroundColor",
                                 "Read()", "ReadKey()", "ReadLine()", "ResetColor()",
                                 "Write()", "WriteLine()" } },
            { "Math",    new[] { "Abs()", "Ceiling()", "Cos()", "Floor()", "Max()", "Min()",
                                 "PI", "Pow()", "Round()", "Sin()", "Sqrt()", "Tan()" } },
            { "File",    new[] { "AppendAllText()", "Copy()", "Delete()", "Exists()",
                                 "Move()", "ReadAllLines()", "ReadAllText()",
                                 "WriteAllLines()", "WriteAllText()" } }
        };

        private static readonly Dictionary<string, string> CallTips =
            new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "WriteLine", "Console.WriteLine(\n    string value\n)\nWrites the value followed by a line terminator." },
            { "Show",      "MessageBox.Show(\n    string text,\n    string caption\n)\nDisplays a message box." },
            { "Pow",       "Math.Pow(\n    double x,\n    double y\n)\nReturns x raised to the power y." },
            { "print",     "print(*objects, sep=' ', end='\\n')\nPython built-in: prints objects to stdout." }
        };

        private void ConfigureAutoComplete()
        {
            // Default Ctrl+Space word list — refreshed per language in SetLanguage().
            RefreshCompletionWords(Language.CSharp);
        }

        private void RefreshCompletionWords(Language lang)
        {
            _editor.AutoCompleteWords.Clear();
            switch (lang)
            {
                case Language.CSharp:
                    _editor.AutoCompleteWords.AddRange(new[]
                    {
                        "abstract", "async", "await", "bool", "break", "case", "catch", "class",
                        "const", "continue", "decimal", "default", "do", "double", "else", "enum",
                        "false", "finally", "float", "for", "foreach", "if", "int", "interface",
                        "internal", "namespace", "new", "null", "object", "override", "private",
                        "protected", "public", "readonly", "return", "sealed", "static", "string",
                        "struct", "switch", "this", "throw", "true", "try", "using", "var",
                        "virtual", "void", "while",
                        "Console", "DateTime", "Dictionary", "Exception", "List", "Math",
                        "String", "StringBuilder", "Task"
                    });
                    break;
                case Language.Python:
                    _editor.AutoCompleteWords.AddRange(new[]
                    {
                        "and", "as", "assert", "break", "class", "continue", "def", "elif",
                        "else", "except", "finally", "for", "from", "global", "if", "import",
                        "in", "is", "lambda", "not", "or", "pass", "raise", "return", "try",
                        "while", "with", "yield", "print", "range", "len", "enumerate", "self"
                    });
                    break;
                case Language.Sql:
                    _editor.AutoCompleteWords.AddRange(new[]
                    {
                        "SELECT", "INSERT", "UPDATE", "DELETE", "FROM", "WHERE", "GROUP BY",
                        "ORDER BY", "HAVING", "JOIN", "INNER JOIN", "LEFT JOIN", "CREATE TABLE",
                        "PRIMARY KEY", "FOREIGN KEY", "DISTINCT", "BETWEEN", "EXISTS"
                    });
                    break;
                default:
                    _editor.AutoCompleteWords.AddRange(MemberLists.Keys);
                    break;
            }
        }

        private void Editor_CharacterAdded(object sender, CharAddedEventArgs e)
        {
            Log("CharacterAdded  → '" + (char.IsControl(e.Character) ? "\\x" + ((int)e.Character).ToString("X2") : e.Character.ToString()) + "'");

            if (e.Character == '.')
            {
                // "Console." style member completion.
                int caret = _editor.CaretPosition;
                string word = caret >= 2 ? _editor.GetWordAt(caret - 2) : string.Empty;
                string[] members;
                if (MemberLists.TryGetValue(word, out members))
                    _editor.ShowCompletion(members, 0);
            }
            else if (e.Character == '(')
            {
                // Function-signature call tip.
                int caret = _editor.CaretPosition;
                string word = caret >= 2 ? _editor.GetWordAt(caret - 2) : string.Empty;
                string tip;
                if (CallTips.TryGetValue(word, out tip))
                {
                    _editor.ShowCallTip(caret, tip);
                    int firstNl = tip.IndexOf('\n');
                    if (firstNl > 0) _editor.SetCallTipHighlight(0, firstNl);
                }
            }
            else if (e.Character == ')')
            {
                _editor.CancelCallTip();
            }
            else if (char.IsLetter(e.Character) && !_editor.IsCompletionActive)
            {
                // Auto-popup after typing 3 identifier characters.
                if (_editor.GetWordFragmentBeforeCaret().Length == 3)
                    _editor.ShowCompletion();
            }
        }

        // ====================================================================
        //  File management
        // ====================================================================

        private void NewDocumentInteractive()
        {
            if (!ConfirmDiscardChanges()) return;
            NewDocument();
        }

        private void NewDocument()
        {
            _editor.Text = string.Empty;
            _currentFilePath = null;
            _currentEncoding = new UTF8Encoding(false);
            SetLanguage(Language.None);
            _editor.ClearAllMarkers();
            _editor.UpdateLineNumberMargin();
            UpdateEncodingChecks();
            UpdateStatus();
            Log("New document created.");
        }

        private void OpenFileInteractive()
        {
            if (!ConfirmDiscardChanges()) return;

            using (var dlg = new OpenFileDialog { Filter = FileFilter })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    OpenFile(dlg.FileName);
            }
        }

        private void OpenFile(string path)
        {
            try
            {
                string content;
                using (var reader = new StreamReader(path, Encoding.Default,
                                                     detectEncodingFromByteOrderMarks: true))
                {
                    content = reader.ReadToEnd();
                    _currentEncoding = reader.CurrentEncoding;
                }

                _suppressEventLog = true;
                try
                {
                    _editor.Text = content;
                }
                finally
                {
                    _suppressEventLog = false;
                }

                _currentFilePath = path;
                _recentFiles.Add(path);
                SetLanguage(LanguageFromExtension(path));
                _editor.ClearAllMarkers();
                _editor.UpdateLineNumberMargin();
                UpdateEncodingChecks();
                UpdateStatus();
                Log("Opened " + path + " (" + EncodingDisplayName(_currentEncoding) + ", " +
                    _editor.LineCount + " lines).");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Could not open the file:\r\n" + ex.Message,
                                "Open File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _recentFiles.Remove(path);
            }
        }

        private bool SaveFile()
        {
            if (_currentFilePath == null)
                return SaveFileAs();
            return SaveTo(_currentFilePath);
        }

        private bool SaveFileAs()
        {
            using (var dlg = new SaveFileDialog
            {
                Filter = FileFilter,
                FileName = Path.GetFileName(_currentFilePath) ?? "Untitled.txt"
            })
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return false;

                if (!SaveTo(dlg.FileName)) return false;
                _currentFilePath = dlg.FileName;
                _recentFiles.Add(dlg.FileName);
                SetLanguage(LanguageFromExtension(dlg.FileName));
                UpdateStatus();
                return true;
            }
        }

        private bool SaveTo(string path)
        {
            try
            {
                File.WriteAllText(path, _editor.Text, _currentEncoding);
                _editor.SetSavePoint();
                UpdateStatus();
                Log("Saved " + path + " (" + EncodingDisplayName(_currentEncoding) + ").");
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "Could not save the file:\r\n" + ex.Message,
                                "Save File", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ConfirmDiscardChanges()
        {
            if (!_editor.IsModified) return true;

            var result = MessageBox.Show(this,
                "The document has unsaved changes. Save them now?",
                "Unsaved Changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.Yes) return SaveFile();
            return true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!ConfirmDiscardChanges())
                e.Cancel = true;
            base.OnFormClosing(e);
        }

        private void RefreshRecentFilesMenu()
        {
            _recentMenu.DropDownItems.Clear();
            if (_recentFiles.Files.Count == 0)
            {
                _recentMenu.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
                return;
            }

            int i = 1;
            foreach (string path in _recentFiles.Files)
            {
                var item = new ToolStripMenuItem("&" + i++ + "  " + path) { Tag = path };
                item.Click += (s, e) =>
                {
                    if (!ConfirmDiscardChanges()) return;
                    OpenFile((string)((ToolStripMenuItem)s).Tag);
                };
                _recentMenu.DropDownItems.Add(item);
            }
            _recentMenu.DropDownItems.Add(new ToolStripSeparator());
            var clear = new ToolStripMenuItem("&Clear List");
            clear.Click += (s, e) => _recentFiles.Clear();
            _recentMenu.DropDownItems.Add(clear);
        }

        private void UpdateEncodingChecks()
        {
            foreach (ToolStripItem item in _encodingMenu.DropDownItems)
            {
                var mi = item as ToolStripMenuItem;
                if (mi != null)
                    mi.Checked = Equals(mi.Tag, _currentEncoding) ||
                                 (mi.Tag is Encoding enc &&
                                  enc.CodePage == _currentEncoding.CodePage &&
                                  BomMatches(enc, _currentEncoding));
            }
        }

        private static bool BomMatches(Encoding a, Encoding b)
        {
            return a.GetPreamble().Length == b.GetPreamble().Length;
        }

        // ====================================================================
        //  Language + samples
        // ====================================================================

        private void SetLanguage(Language lang)
        {
            _editor.Language = lang;
            RefreshCompletionWords(lang);
            foreach (ToolStripMenuItem item in _languageMenu.DropDownItems)
                item.Checked = (Language)item.Tag == lang;
            UpdateStatus();
            Log("Language set to " + LanguageDisplayName(lang) + ".");
        }

        private static Language LanguageFromExtension(string path)
        {
            switch ((Path.GetExtension(path) ?? "").ToLowerInvariant())
            {
                case ".cs": return Language.CSharp;
                case ".cpp": case ".cxx": case ".cc": case ".c":
                case ".h": case ".hpp": return Language.Cpp;
                case ".xml": case ".csproj": case ".config": return Language.Xml;
                case ".json": return Language.Json;
                case ".sql": return Language.Sql;
                case ".html": case ".htm": return Language.Html;
                case ".py": return Language.Python;
                default: return Language.None;
            }
        }

        private static string LanguageDisplayName(Language lang)
        {
            switch (lang)
            {
                case Language.None: return "Plain Text";
                case Language.CSharp: return "C#";
                case Language.Cpp: return "C++";
                case Language.Xml: return "XML";
                case Language.Json: return "JSON";
                case Language.Sql: return "SQL";
                case Language.Html: return "HTML";
                case Language.Python: return "Python";
                default: return lang.ToString();
            }
        }

        private static string EncodingDisplayName(Encoding enc)
        {
            if (enc is UTF8Encoding)
                return enc.GetPreamble().Length > 0 ? "UTF-8 BOM" : "UTF-8";
            if (enc is UnicodeEncoding) return "UTF-16";
            return enc.WebName.ToUpperInvariant();
        }

        private void LoadStartupSample()
        {
            string sample = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                         "Samples", "Example.cs");
            if (File.Exists(sample))
                OpenFile(sample);
            else
                SetLanguage(Language.CSharp);
        }

        // ====================================================================
        //  Feature helpers
        // ====================================================================

        private void ShowFindPanel()
        {
            _findPanel.Visible = true;
            _findPanel.FocusSearch();
        }

        private void ShowGoToLine()
        {
            using (var dlg = new GoToLineDialog(_editor.LineCount, _editor.CurrentLine))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    _editor.GoToLine(dlg.SelectedLine);
            }
        }

        private void GoToNextBookmark()
        {
            int next = _editor.FindNextMarker(_editor.CurrentLine + 1, MarkerKind.Bookmark);
            if (next < 0) next = _editor.FindNextMarker(0, MarkerKind.Bookmark); // wrap
            if (next >= 0) _editor.GoToLine(next);
            else Log("No bookmarks set.");
        }

        private void ApplyIndicatorToSelection(IndicatorKind kind)
        {
            int start = _editor.SelectionStart;
            int len = _editor.SelectionEnd - start;
            if (len <= 0)
            {
                Log("Select some text first to apply an indicator.");
                return;
            }
            _editor.FillIndicator(kind, start, len);
            Log(kind + " indicator applied to " + len + " byte(s).");
        }

        private void HighlightWordUnderCaret()
        {
            string word = _editor.GetWordAt(_editor.CaretPosition);
            if (word.Length == 0) return;
            int n = _editor.HighlightAllOccurrences(word,
                        SearchFlags.MatchCase | SearchFlags.WholeWord);
            Log("Highlighted " + n + " occurrence(s) of \"" + word + "\".");
        }

        private void WrapSelectionInRegion()
        {
            using (_editor.BeginUndoAction())
            {
                int start = _editor.SelectionStart;
                int end = _editor.SelectionEnd;
                _editor.InsertText(end, "\r\n#endregion");
                _editor.InsertText(start, "#region Custom\r\n");
            }
            Log("Selection wrapped in #region (single undo step).");
        }

        private void SimulateDiagnostics()
        {
            // Pretend a compiler ran: mark lines containing "TODO" as
            // warnings and lines containing "FIXME" as errors, with
            // squiggles under the token.
            _editor.ClearMarkers(MarkerKind.Error);
            _editor.ClearMarkers(MarkerKind.Warning);
            _editor.ClearIndicatorAll(IndicatorKind.ErrorSquiggle);
            _editor.ClearIndicatorAll(IndicatorKind.WarningSquiggle);

            int errors = 0, warnings = 0;
            foreach (var m in _editor.FindAll("FIXME", SearchFlags.MatchCase))
            {
                _editor.AddMarker(_editor.LineFromPosition(m.Position), MarkerKind.Error);
                _editor.FillIndicator(IndicatorKind.ErrorSquiggle, m.Position, m.Length);
                errors++;
            }
            foreach (var m in _editor.FindAll("TODO", SearchFlags.MatchCase))
            {
                _editor.AddMarker(_editor.LineFromPosition(m.Position), MarkerKind.Warning);
                _editor.FillIndicator(IndicatorKind.WarningSquiggle, m.Position, m.Length);
                warnings++;
            }
            Log(string.Format("Diagnostics: {0} error(s) (FIXME), {1} warning(s) (TODO).",
                errors, warnings));
        }

        private void ShowAbout()
        {
            MessageBox.Show(this,
                "Scintilla Wrapper Demo\r\n\r\n" +
                "A professional C# WinForms wrapper around the native Scintilla " +
                "editing engine, plus this demonstration application.\r\n\r\n" +
                "Engine: " + (ScintillaWrapper.Interop.NativeLoader.LoadedScintillaPath ?? "(not loaded)") +
                "\r\nLexers: " + (ScintillaWrapper.Interop.NativeLoader.LoadedLexillaPath ??
                                  (ScintillaWrapper.Interop.NativeLoader.IsLegacySciLexer
                                      ? "built into SciLexer.dll" : "(none — highlighting disabled)")),
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
