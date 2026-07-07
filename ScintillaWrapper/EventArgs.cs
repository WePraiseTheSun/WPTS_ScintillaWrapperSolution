using System;

namespace ScintillaWrapper
{
    /// <summary>Raised when a character has been typed into the document.</summary>
    public class CharAddedEventArgs : EventArgs
    {
        public CharAddedEventArgs(char ch) { Character = ch; }
        /// <summary>The character that was added.</summary>
        public char Character { get; private set; }
    }

    /// <summary>Raised when the caret position changes.</summary>
    public class CaretMovedEventArgs : EventArgs
    {
        public CaretMovedEventArgs(int position, int line, int column)
        {
            Position = position;
            Line = line;
            Column = column;
        }

        /// <summary>Zero-based byte position of the caret.</summary>
        public int Position { get; private set; }
        /// <summary>Zero-based line index.</summary>
        public int Line { get; private set; }
        /// <summary>Zero-based column index.</summary>
        public int Column { get; private set; }
    }

    /// <summary>Raised when the selection range changes.</summary>
    public class SelectionChangedEventArgs : EventArgs
    {
        public SelectionChangedEventArgs(int start, int end)
        {
            SelectionStart = start;
            SelectionEnd = end;
        }

        public int SelectionStart { get; private set; }
        public int SelectionEnd { get; private set; }
        public int SelectionLength { get { return SelectionEnd - SelectionStart; } }
        public bool IsEmpty { get { return SelectionStart == SelectionEnd; } }
    }

    /// <summary>Raised when text is inserted into or deleted from the document.</summary>
    public class ModifiedEventArgs : EventArgs
    {
        public ModifiedEventArgs(int position, int length, int linesAdded,
                                 bool isInsert, bool isUserAction, string text)
        {
            Position = position;
            Length = length;
            LinesAdded = linesAdded;
            IsInsert = isInsert;
            IsUserAction = isUserAction;
            Text = text;
        }

        /// <summary>Position at which the change starts.</summary>
        public int Position { get; private set; }
        /// <summary>Number of bytes inserted or deleted.</summary>
        public int Length { get; private set; }
        /// <summary>Number of lines added (negative for deletions).</summary>
        public int LinesAdded { get; private set; }
        /// <summary>True for insertion, false for deletion.</summary>
        public bool IsInsert { get; private set; }
        /// <summary>True when the change was made directly by the user.</summary>
        public bool IsUserAction { get; private set; }
        /// <summary>The inserted / deleted text (may be null for some notifications).</summary>
        public string Text { get; private set; }
    }

    /// <summary>Raised when a fold header's level changes.</summary>
    public class FoldChangedEventArgs : EventArgs
    {
        public FoldChangedEventArgs(int line, int levelNow, int levelPrev)
        {
            Line = line;
            LevelNow = levelNow;
            LevelPrev = levelPrev;
        }

        public int Line { get; private set; }
        public int LevelNow { get; private set; }
        public int LevelPrev { get; private set; }
    }

    /// <summary>Raised when a sensitive margin is clicked.</summary>
    public class MarginClickedEventArgs : EventArgs
    {
        public MarginClickedEventArgs(int margin, int position, int line, int modifiers)
        {
            Margin = margin;
            Position = position;
            Line = line;
            Modifiers = modifiers;
        }

        /// <summary>Index of the margin that was clicked.</summary>
        public int Margin { get; private set; }
        /// <summary>Document position at the start of the clicked line.</summary>
        public int Position { get; private set; }
        /// <summary>Zero-based line index of the click.</summary>
        public int Line { get; private set; }
        /// <summary>Raw SCMOD_* keyboard modifier flags.</summary>
        public int Modifiers { get; private set; }
    }

    /// <summary>Raised when an item is chosen from the autocompletion list.</summary>
    public class AutoCompleteSelectedEventArgs : EventArgs
    {
        public AutoCompleteSelectedEventArgs(string text, int position)
        {
            Text = text;
            Position = position;
        }

        /// <summary>Text of the selected list item.</summary>
        public string Text { get; private set; }
        /// <summary>Position where the completion word starts.</summary>
        public int Position { get; private set; }
    }

    /// <summary>Raised when the editor zoom factor changes.</summary>
    public class ZoomChangedEventArgs : EventArgs
    {
        public ZoomChangedEventArgs(int zoom) { Zoom = zoom; }
        /// <summary>Zoom in points relative to the base font size.</summary>
        public int Zoom { get; private set; }
    }

    /// <summary>Raised when the mouse dwells (hovers) over a position.</summary>
    public class DwellEventArgs : EventArgs
    {
        public DwellEventArgs(int position, int x, int y)
        {
            Position = position;
            X = x;
            Y = y;
        }

        public int Position { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }
    }
}
