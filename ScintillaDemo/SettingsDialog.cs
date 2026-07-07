using System;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;
using ScintillaWrapper;

namespace ScintillaDemo
{
    /// <summary>
    /// Editor options dialog. Every change applies to the live editor
    /// immediately; Cancel restores the values captured on open.
    /// </summary>
    public class SettingsDialog : Form
    {
        private readonly ScintillaEditor _editor;

        private readonly ComboBox _font = new ComboBox();
        private readonly NumericUpDown _fontSize = new NumericUpDown();
        private readonly NumericUpDown _tabSize = new NumericUpDown();
        private readonly CheckBox _tabsToSpaces = new CheckBox();
        private readonly CheckBox _showWhitespace = new CheckBox();
        private readonly CheckBox _wordWrap = new CheckBox();
        private readonly CheckBox _lineNumbers = new CheckBox();
        private readonly CheckBox _folding = new CheckBox();
        private readonly CheckBox _indentGuides = new CheckBox();
        private readonly CheckBox _currentLine = new CheckBox();

        // Snapshot for Cancel.
        private readonly string _oldFont;
        private readonly int _oldSize, _oldTab;
        private readonly bool _oldUseTabs, _oldWs, _oldWrap, _oldNums, _oldFold, _oldGuides, _oldCurLine;

        public SettingsDialog(ScintillaEditor editor)
        {
            _editor = editor ?? throw new ArgumentNullException("editor");

            _oldFont = editor.EditorFontName;
            _oldSize = editor.EditorFontSize;
            _oldTab = editor.TabWidth;
            _oldUseTabs = editor.UseTabs;
            _oldWs = editor.WhitespaceVisibility != WhitespaceMode.Invisible;
            _oldWrap = editor.WrapMode != WrapMode.None;
            _oldNums = editor.ShowLineNumbers;
            _oldFold = editor.FoldingEnabled;
            _oldGuides = editor.ShowIndentationGuides;
            _oldCurLine = editor.HighlightCurrentLine;

            BuildUi();
            LoadValues();
            WireEvents();
        }

        private void BuildUi()
        {
            Text = "Editor Options";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(360, 330);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 2,
                RowCount = 11
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            _font.DropDownStyle = ComboBoxStyle.DropDownList;
            _font.Dock = DockStyle.Fill;
            using (var installed = new InstalledFontCollection())
            {
                _font.Items.AddRange(installed.Families
                    .Select(f => (object)f.Name).ToArray());
            }

            _fontSize.Minimum = 6; _fontSize.Maximum = 48;
            _tabSize.Minimum = 1; _tabSize.Maximum = 16;

            _tabsToSpaces.Text = "Convert tabs to spaces";
            _showWhitespace.Text = "Show whitespace";
            _wordWrap.Text = "Word wrap";
            _lineNumbers.Text = "Line numbers";
            _folding.Text = "Code folding";
            _indentGuides.Text = "Indentation guides";
            _currentLine.Text = "Highlight current line";

            int row = 0;
            AddRow(layout, ref row, "Font:", _font);
            AddRow(layout, ref row, "Font size:", _fontSize);
            AddRow(layout, ref row, "Tab size:", _tabSize);
            foreach (var cb in new[] { _tabsToSpaces, _showWhitespace, _wordWrap,
                                       _lineNumbers, _folding, _indentGuides, _currentLine })
            {
                cb.AutoSize = true;
                layout.Controls.Add(cb, 1, row++);
            }

            var buttons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(8)
            };
            var ok = new Button { Text = "OK", DialogResult = DialogResult.OK };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(ok);
            buttons.Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;

            Controls.Add(layout);
            Controls.Add(buttons);

            FormClosed += (s, e) =>
            {
                if (DialogResult != DialogResult.OK)
                    RestoreSnapshot();
            };
        }

        private static void AddRow(TableLayoutPanel layout, ref int row, string caption, Control control)
        {
            layout.Controls.Add(new Label
            {
                Text = caption,
                AutoSize = true,
                Anchor = AnchorStyles.Left
            }, 0, row);
            layout.Controls.Add(control, 1, row);
            row++;
        }

        private void LoadValues()
        {
            _font.SelectedItem = _oldFont;
            if (_font.SelectedIndex < 0 && _font.Items.Count > 0)
                _font.SelectedIndex = 0;
            _fontSize.Value = Math.Max(_fontSize.Minimum, Math.Min(_fontSize.Maximum, _oldSize));
            _tabSize.Value = Math.Max(_tabSize.Minimum, Math.Min(_tabSize.Maximum, _oldTab));
            _tabsToSpaces.Checked = !_oldUseTabs;
            _showWhitespace.Checked = _oldWs;
            _wordWrap.Checked = _oldWrap;
            _lineNumbers.Checked = _oldNums;
            _folding.Checked = _oldFold;
            _indentGuides.Checked = _oldGuides;
            _currentLine.Checked = _oldCurLine;
        }

        private void WireEvents()
        {
            _font.SelectedIndexChanged += (s, e) => ApplyFont();
            _fontSize.ValueChanged += (s, e) => ApplyFont();
            _tabSize.ValueChanged += (s, e) => _editor.TabWidth = (int)_tabSize.Value;
            _tabsToSpaces.CheckedChanged += (s, e) => _editor.UseTabs = !_tabsToSpaces.Checked;
            _showWhitespace.CheckedChanged += (s, e) =>
                _editor.WhitespaceVisibility = _showWhitespace.Checked
                    ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible;
            _wordWrap.CheckedChanged += (s, e) =>
                _editor.WrapMode = _wordWrap.Checked ? WrapMode.Word : WrapMode.None;
            _lineNumbers.CheckedChanged += (s, e) => _editor.ShowLineNumbers = _lineNumbers.Checked;
            _folding.CheckedChanged += (s, e) => _editor.FoldingEnabled = _folding.Checked;
            _indentGuides.CheckedChanged += (s, e) => _editor.ShowIndentationGuides = _indentGuides.Checked;
            _currentLine.CheckedChanged += (s, e) => _editor.HighlightCurrentLine = _currentLine.Checked;
        }

        private void ApplyFont()
        {
            if (_font.SelectedItem == null) return;
            _editor.SetEditorFont((string)_font.SelectedItem, (int)_fontSize.Value);
        }

        private void RestoreSnapshot()
        {
            _editor.SetEditorFont(_oldFont, _oldSize);
            _editor.TabWidth = _oldTab;
            _editor.UseTabs = _oldUseTabs;
            _editor.WhitespaceVisibility = _oldWs ? WhitespaceMode.VisibleAlways : WhitespaceMode.Invisible;
            _editor.WrapMode = _oldWrap ? WrapMode.Word : WrapMode.None;
            _editor.ShowLineNumbers = _oldNums;
            _editor.FoldingEnabled = _oldFold;
            _editor.ShowIndentationGuides = _oldGuides;
            _editor.HighlightCurrentLine = _oldCurLine;
        }
    }
}
