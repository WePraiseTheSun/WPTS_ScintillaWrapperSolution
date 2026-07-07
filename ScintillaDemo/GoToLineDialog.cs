using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScintillaDemo
{
    /// <summary>Small "Go To Line" dialog.</summary>
    public class GoToLineDialog : Form
    {
        private readonly NumericUpDown _line = new NumericUpDown();

        /// <summary>Zero-based line the user selected.</summary>
        public int SelectedLine { get { return (int)_line.Value - 1; } }

        public GoToLineDialog(int maxLine, int currentLine)
        {
            Text = "Go To Line";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(260, 100);

            var label = new Label
            {
                Text = "Line number (1–" + maxLine + "):",
                AutoSize = true,
                Location = new Point(12, 12)
            };

            _line.Minimum = 1;
            _line.Maximum = Math.Max(1, maxLine);
            _line.Value = Math.Min(_line.Maximum, Math.Max(1, currentLine + 1));
            _line.Location = new Point(12, 34);
            _line.Width = 120;
            _line.Select(0, _line.Value.ToString().Length);

            var ok = new Button
            {
                Text = "Go",
                DialogResult = DialogResult.OK,
                Location = new Point(90, 66)
            };
            var cancel = new Button
            {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(172, 66)
            };

            AcceptButton = ok;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { label, _line, ok, cancel });
        }
    }
}
