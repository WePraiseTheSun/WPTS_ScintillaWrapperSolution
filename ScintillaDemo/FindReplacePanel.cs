using System;
using System.Drawing;
using System.Windows.Forms;
using ScintillaWrapper;

namespace ScintillaDemo
{
    /// <summary>
    /// Docked Find &amp; Replace panel demonstrating the wrapper's search API:
    /// Find Next/Previous, Replace, Replace All, regex, match case,
    /// whole word, and highlight-all.
    /// </summary>
    public class FindReplacePanel : UserControl
    {
        private readonly TextBox _findBox = new TextBox();
        private readonly TextBox _replaceBox = new TextBox();
        private readonly CheckBox _matchCase = new CheckBox();
        private readonly CheckBox _wholeWord = new CheckBox();
        private readonly CheckBox _regex = new CheckBox();
        private readonly CheckBox _highlightAll = new CheckBox();
        private readonly Button _findNext = new Button();
        private readonly Button _findPrev = new Button();
        private readonly Button _replace = new Button();
        private readonly Button _replaceAll = new Button();
        private readonly Button _close = new Button();
        private readonly Label _status = new Label();

        private ScintillaEditor _editor;

        /// <summary>Raised when the user asks to close the panel.</summary>
        public event EventHandler CloseRequested;

        public FindReplacePanel()
        {
            BuildUi();
        }

        /// <summary>Attaches the panel to an editor instance.</summary>
        public void Attach(ScintillaEditor editor)
        {
            _editor = editor;
        }

        /// <summary>Puts focus into the search box, seeding it with the selection.</summary>
        public void FocusSearch()
        {
            if (_editor != null)
            {
                string sel = _editor.SelectedText;
                if (!string.IsNullOrEmpty(sel) && !sel.Contains("\n"))
                    _findBox.Text = sel;
            }
            _findBox.SelectAll();
            _findBox.Focus();
        }

        private SearchFlags CurrentFlags
        {
            get
            {
                var flags = SearchFlags.None;
                if (_matchCase.Checked) flags |= SearchFlags.MatchCase;
                if (_wholeWord.Checked) flags |= SearchFlags.WholeWord;
                if (_regex.Checked) flags |= SearchFlags.Regex | SearchFlags.Posix;
                return flags;
            }
        }

        private void BuildUi()
        {
            Height = 92;
            Dock = DockStyle.Top;
            BackColor = SystemColors.Control;
            Padding = new Padding(6);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 8,
                RowCount = 2
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));           // label
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));      // textbox
            for (int i = 0; i < 6; i++)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var findLabel = new Label { Text = "Find:", AutoSize = true, Anchor = AnchorStyles.Left };
            var replLabel = new Label { Text = "Replace:", AutoSize = true, Anchor = AnchorStyles.Left };

            _findBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            _replaceBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;

            _findNext.Text = "Find Next";
            _findPrev.Text = "Find Prev";
            _replace.Text = "Replace";
            _replaceAll.Text = "Replace All";
            _close.Text = "✕";
            _close.Width = 28;

            _matchCase.Text = "Match case";
            _wholeWord.Text = "Whole word";
            _regex.Text = "Regex";
            _highlightAll.Text = "Highlight all";
            foreach (var cb in new[] { _matchCase, _wholeWord, _regex, _highlightAll })
            {
                cb.AutoSize = true;
                cb.Anchor = AnchorStyles.Left;
            }

            _status.AutoSize = true;
            _status.Anchor = AnchorStyles.Left;
            _status.ForeColor = Color.DimGray;

            layout.Controls.Add(findLabel, 0, 0);
            layout.Controls.Add(_findBox, 1, 0);
            layout.Controls.Add(_findNext, 2, 0);
            layout.Controls.Add(_findPrev, 3, 0);
            layout.Controls.Add(_matchCase, 4, 0);
            layout.Controls.Add(_wholeWord, 5, 0);
            layout.Controls.Add(_regex, 6, 0);
            layout.Controls.Add(_close, 7, 0);

            layout.Controls.Add(replLabel, 0, 1);
            layout.Controls.Add(_replaceBox, 1, 1);
            layout.Controls.Add(_replace, 2, 1);
            layout.Controls.Add(_replaceAll, 3, 1);
            layout.Controls.Add(_highlightAll, 4, 1);
            layout.Controls.Add(_status, 5, 1);
            layout.SetColumnSpan(_status, 3);

            Controls.Add(layout);

            // --- Behaviour -----------------------------------------------------
            _findNext.Click += (s, e) => DoFind(forward: true);
            _findPrev.Click += (s, e) => DoFind(forward: false);
            _replace.Click += (s, e) => DoReplace();
            _replaceAll.Click += (s, e) => DoReplaceAll();
            _close.Click += (s, e) =>
            {
                var h = CloseRequested;
                if (h != null) h(this, EventArgs.Empty);
            };

            _findBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { DoFind(!e.Shift); e.SuppressKeyPress = true; }
                if (e.KeyCode == Keys.Escape)
                {
                    var h = CloseRequested;
                    if (h != null) h(this, EventArgs.Empty);
                }
            };
            _replaceBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { DoReplace(); e.SuppressKeyPress = true; }
            };

            _findBox.TextChanged += (s, e) => UpdateHighlight();
            _highlightAll.CheckedChanged += (s, e) => UpdateHighlight();
            _matchCase.CheckedChanged += (s, e) => UpdateHighlight();
            _wholeWord.CheckedChanged += (s, e) => UpdateHighlight();
            _regex.CheckedChanged += (s, e) => UpdateHighlight();
        }

        private void DoFind(bool forward)
        {
            if (_editor == null || _findBox.Text.Length == 0) return;

            bool found = forward
                ? _editor.FindNextAndSelect(_findBox.Text, CurrentFlags)
                : _editor.FindPreviousAndSelect(_findBox.Text, CurrentFlags);

            _status.Text = found ? "" : "No matches found.";
            if (!found) System.Media.SystemSounds.Asterisk.Play();
        }

        private void DoReplace()
        {
            if (_editor == null || _findBox.Text.Length == 0) return;
            _editor.ReplaceNext(_findBox.Text, _replaceBox.Text, CurrentFlags);
            UpdateHighlight();
        }

        private void DoReplaceAll()
        {
            if (_editor == null || _findBox.Text.Length == 0) return;
            int count = _editor.ReplaceAll(_findBox.Text, _replaceBox.Text, CurrentFlags);
            _status.Text = count + " occurrence(s) replaced.";
            UpdateHighlight();
        }

        private void UpdateHighlight()
        {
            if (_editor == null) return;
            if (_highlightAll.Checked && _findBox.Text.Length > 0)
            {
                int n = _editor.HighlightAllOccurrences(_findBox.Text, CurrentFlags);
                _status.Text = n + " match(es).";
            }
            else
            {
                _editor.ClearIndicatorAll(IndicatorKind.SearchHighlight);
                _status.Text = "";
            }
        }
    }
}
