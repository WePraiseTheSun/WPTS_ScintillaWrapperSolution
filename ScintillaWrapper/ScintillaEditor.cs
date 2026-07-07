using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using ScintillaWrapper.Interop;

namespace ScintillaWrapper
{
    /// <summary>
    /// A reusable WinForms control that hosts the native Scintilla editing
    /// engine and exposes it through a clean, object-oriented .NET API.
    ///
    /// The control creates the real Scintilla window (window class
    /// "Scintilla") as its own HWND, communicates with it through the
    /// high-performance direct-function interface, and converts Scintilla's
    /// WM_NOTIFY notifications into ordinary .NET events.
    /// </summary>
    /// <remarks>
    /// Thread safety: like all WinForms controls this class must only be
    /// accessed from the UI thread that created it. Every message call is
    /// guarded and will throw <see cref="InvalidOperationException"/> when
    /// invoked from a different thread.
    /// </remarks>
    [Designer("System.Windows.Forms.Design.ControlDesigner, System.Design")]
    [DefaultEvent("TextChanged")]
    public partial class ScintillaEditor : Control
    {
        private NativeMethods.SciFnDirect _directFunction;
        private IntPtr _directPointer = IntPtr.Zero;
        private bool _disposed;

        // Cached state used to raise CaretMoved / SelectionChanged only on change.
        private int _lastCaretPos = -1;
        private int _lastSelStart = -1;
        private int _lastSelEnd = -1;

        /// <summary>Creates a new Scintilla editor control.</summary>
        public ScintillaEditor()
        {
            // The native engine must be resident before CreateParams asks
            // for the "Scintilla" window class.
            if (!DesignMode && !IsDesignHost())
                NativeLoader.EnsureLoaded();

            SetStyle(ControlStyles.UserPaint, false);           // native paints itself
            SetStyle(ControlStyles.StandardClick, true);
            SetStyle(ControlStyles.StandardDoubleClick, true);
            SetStyle(ControlStyles.Selectable, true);
        }

        private static bool IsDesignHost()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
        }

        #region Window creation / direct access

        /// <summary>
        /// Requests that the underlying HWND be created with the native
        /// Scintilla window class instead of a generic WinForms window.
        /// </summary>
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (!IsDesignHost())
                    cp.ClassName = "Scintilla";
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (IsDesignHost())
                return;

            // Acquire the direct-call interface for fast messaging.
            IntPtr fn = NativeMethods.SendMessage(Handle, SciMsg.SCI_GETDIRECTFUNCTION,
                                                  IntPtr.Zero, IntPtr.Zero);
            _directPointer = NativeMethods.SendMessage(Handle, SciMsg.SCI_GETDIRECTPOINTER,
                                                       IntPtr.Zero, IntPtr.Zero);
            if (fn != IntPtr.Zero && _directPointer != IntPtr.Zero)
            {
                _directFunction = (NativeMethods.SciFnDirect)Marshal
                    .GetDelegateForFunctionPointer(fn, typeof(NativeMethods.SciFnDirect));
            }

            InitializeDefaults();
        }

        /// <summary>Applies sensible defaults after the native window exists.</summary>
        private void InitializeDefaults()
        {
            Send(SciMsg.SCI_SETCODEPAGE, SciMsg.SC_CP_UTF8);   // full Unicode
            Send(SciMsg.SCI_SETTABWIDTH, 4);
            Send(SciMsg.SCI_SETINDENT, 4);
            Send(SciMsg.SCI_SETUSETABS, 0);
            Send(SciMsg.SCI_SETTABINDENTS, 1);
            Send(SciMsg.SCI_SETBACKSPACEUNINDENTS, 1);
            Send(SciMsg.SCI_SETSCROLLWIDTH, 1);
            Send(SciMsg.SCI_SETSCROLLWIDTHTRACKING, 1);
            Send(SciMsg.SCI_SETEOLMODE, SciMsg.SC_EOL_CRLF);
            Send(SciMsg.SCI_SETMULTIPLESELECTION, 1);
            Send(SciMsg.SCI_SETADDITIONALSELECTIONTYPING, 1);
            Send(SciMsg.SCI_SETMULTIPASTE, SciMsg.SC_MULTIPASTE_EACH);
            Send(SciMsg.SCI_SETMOUSEDWELLTIME, 500);

            InitializeMarkers();
            InitializeIndicators();

            // Honour a Language assigned before the handle existed
            // (e.g. via object initializer or the designer).
            if (_language != Language.None)
                SelectLexer(_language);

            ApplyTheme(_currentTheme ?? EditorTheme.Light);
            UpdateLineNumberMargin();
        }

        /// <summary>
        /// Sends a raw message to the native control. This is the public
        /// escape hatch for anything the typed API does not cover.
        /// </summary>
        /// <exception cref="InvalidOperationException">Called from a non-UI thread.</exception>
        public IntPtr Send(int message, IntPtr wParam, IntPtr lParam)
        {
            ThrowIfDisposed();
            if (InvokeRequired)
                throw new InvalidOperationException(
                    "ScintillaEditor must be accessed from the UI thread that created it. " +
                    "Use Control.Invoke/BeginInvoke to marshal the call.");

            if (!IsHandleCreated)
                CreateHandle();

            if (_directFunction != null)
                return _directFunction(_directPointer, message, wParam, lParam);

            return NativeMethods.SendMessage(Handle, message, wParam, lParam);
        }

        /// <summary>Convenience overload for integer parameters.</summary>
        public int Send(int message, int wParam = 0, int lParam = 0)
        {
            return (int)Send(message, new IntPtr(wParam), new IntPtr(lParam));
        }

        /// <summary>
        /// Alias of <see cref="Send(int, IntPtr, IntPtr)"/> — sends any raw
        /// SCI_* message directly to the engine.
        /// </summary>
        public IntPtr DirectMessage(int message, IntPtr wParam, IntPtr lParam)
        {
            return Send(message, wParam, lParam);
        }

        /// <summary>Sends a message whose lParam is a UTF-8 string.</summary>
        public int SendString(int message, int wParam, string lParam)
        {
            if (lParam == null) lParam = string.Empty;
            byte[] bytes = GetUtf8ZBytes(lParam);
            unsafe
            {
                fixed (byte* p = bytes)
                    return (int)Send(message, new IntPtr(wParam), new IntPtr(p));
            }
        }

        /// <summary>Sends a message whose wParam and lParam are UTF-8 strings.</summary>
        internal int SendStringString(int message, string wParam, string lParam)
        {
            byte[] w = GetUtf8ZBytes(wParam ?? string.Empty);
            byte[] l = GetUtf8ZBytes(lParam ?? string.Empty);
            unsafe
            {
                fixed (byte* pw = w)
                fixed (byte* pl = l)
                    return (int)Send(message, new IntPtr(pw), new IntPtr(pl));
            }
        }

        private static byte[] GetUtf8ZBytes(string s)
        {
            byte[] raw = Encoding.UTF8.GetBytes(s);
            byte[] z = new byte[raw.Length + 1];
            Buffer.BlockCopy(raw, 0, z, 0, raw.Length);
            return z; // trailing NUL
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);
        }

        protected override void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                _disposed = true;
                _directFunction = null;
                _directPointer = IntPtr.Zero;
            }
            base.Dispose(disposing);
        }

        #endregion

        #region Notification handling → .NET events

        /// <summary>Occurs when the document text changes.</summary>
        public new event EventHandler TextChanged;
        /// <summary>Occurs when a character is typed by the user.</summary>
        public event EventHandler<CharAddedEventArgs> CharacterAdded;
        /// <summary>Occurs when the caret moves.</summary>
        public event EventHandler<CaretMovedEventArgs> CaretMoved;
        /// <summary>Occurs when the selection range changes.</summary>
        public event EventHandler<SelectionChangedEventArgs> SelectionChanged;
        /// <summary>Occurs on any insertion or deletion, with details.</summary>
        public event EventHandler<ModifiedEventArgs> Modified;
        /// <summary>Occurs when a fold header level changes.</summary>
        public event EventHandler<FoldChangedEventArgs> FoldChanged;
        /// <summary>Occurs when a sensitive margin is clicked.</summary>
        public event EventHandler<MarginClickedEventArgs> MarginClicked;
        /// <summary>Occurs when the document returns to its saved state.</summary>
        public event EventHandler SavePointReached;
        /// <summary>Occurs when the document departs from its saved state.</summary>
        public event EventHandler SavePointLeft;
        /// <summary>Occurs when an autocompletion item is accepted.</summary>
        public event EventHandler<AutoCompleteSelectedEventArgs> AutoCompleteSelected;
        /// <summary>Occurs when the zoom level changes.</summary>
        public event EventHandler<ZoomChangedEventArgs> ZoomChanged;
        /// <summary>Occurs when the mouse dwells over the editor.</summary>
        public event EventHandler<DwellEventArgs> DwellStart;
        /// <summary>Occurs when a dwell ends.</summary>
        public event EventHandler DwellEnd;

        protected override void WndProc(ref Message m)
        {
            // WinForms reflects WM_NOTIFY from the parent back to us.
            if (m.Msg == (NativeMethods.WM_REFLECT + NativeMethods.WM_NOTIFY))
            {
                var scn = (SCNotification)Marshal.PtrToStructure(m.LParam, typeof(SCNotification));
                DispatchNotification(ref scn);
                return;
            }
            base.WndProc(ref m);
        }

        private void DispatchNotification(ref SCNotification scn)
        {
            switch (scn.nmhdr.code)
            {
                case SciNotify.SCN_CHARADDED:
                    OnCharacterAdded(new CharAddedEventArgs((char)scn.ch));
                    break;

                case SciNotify.SCN_UPDATEUI:
                    if ((scn.updated & (SciNotify.SC_UPDATE_SELECTION | SciNotify.SC_UPDATE_CONTENT)) != 0)
                        RaiseCaretAndSelectionEvents();
                    UpdateBraceHighlight();
                    break;

                case SciNotify.SCN_MODIFIED:
                    HandleModified(ref scn);
                    break;

                case SciNotify.SCN_MARGINCLICK:
                    HandleMarginClick(ref scn);
                    break;

                case SciNotify.SCN_SAVEPOINTREACHED:
                    var spr = SavePointReached;
                    if (spr != null) spr(this, EventArgs.Empty);
                    break;

                case SciNotify.SCN_SAVEPOINTLEFT:
                    var spl = SavePointLeft;
                    if (spl != null) spl(this, EventArgs.Empty);
                    break;

                case SciNotify.SCN_AUTOCSELECTION:
                case SciNotify.SCN_AUTOCCOMPLETED:
                    {
                        string text = PtrToUtf8String(scn.text);
                        var h = AutoCompleteSelected;
                        if (h != null)
                            h(this, new AutoCompleteSelectedEventArgs(text, scn.position.ToInt32()));
                    }
                    break;

                case SciNotify.SCN_ZOOM:
                    {
                        var h = ZoomChanged;
                        if (h != null)
                            h(this, new ZoomChangedEventArgs(Send(SciMsg.SCI_GETZOOM)));
                    }
                    break;

                case SciNotify.SCN_DWELLSTART:
                    {
                        var h = DwellStart;
                        if (h != null)
                            h(this, new DwellEventArgs(scn.position.ToInt32(), scn.x, scn.y));
                    }
                    break;

                case SciNotify.SCN_DWELLEND:
                    {
                        var h = DwellEnd;
                        if (h != null) h(this, EventArgs.Empty);
                    }
                    break;
            }
        }

        private void HandleModified(ref SCNotification scn)
        {
            int type = scn.modificationType;
            bool insert = (type & SciNotify.SC_MOD_INSERTTEXT) != 0;
            bool delete = (type & SciNotify.SC_MOD_DELETETEXT) != 0;

            if (insert || delete)
            {
                string text = null;
                int length = scn.length.ToInt32();
                if (scn.text != IntPtr.Zero && length > 0 && length < 1 << 20)
                {
                    var bytes = new byte[length];
                    Marshal.Copy(scn.text, bytes, 0, length);
                    text = Encoding.UTF8.GetString(bytes);
                }

                var args = new ModifiedEventArgs(
                    scn.position.ToInt32(), length, scn.linesAdded.ToInt32(),
                    insert, (type & SciNotify.SC_PERFORMED_USER) != 0, text);

                var mod = Modified;
                if (mod != null) mod(this, args);

                var tc = TextChanged;
                if (tc != null) tc(this, EventArgs.Empty);
            }

            if ((type & SciNotify.SC_MOD_CHANGEFOLD) != 0)
            {
                var h = FoldChanged;
                if (h != null)
                    h(this, new FoldChangedEventArgs(scn.line.ToInt32(),
                                                     scn.foldLevelNow, scn.foldLevelPrev));
            }
        }

        private void HandleMarginClick(ref SCNotification scn)
        {
            int line = Send(SciMsg.SCI_LINEFROMPOSITION, scn.position.ToInt32());

            // Built-in behaviour: clicking the fold margin toggles the fold.
            if (scn.margin == FoldMarginIndex)
            {
                int level = Send(SciMsg.SCI_GETFOLDLEVEL, line);
                if ((level & SciMsg.SC_FOLDLEVELHEADERFLAG) != 0)
                    Send(SciMsg.SCI_TOGGLEFOLD, line);
            }

            var h = MarginClicked;
            if (h != null)
                h(this, new MarginClickedEventArgs(scn.margin, scn.position.ToInt32(),
                                                   line, scn.modifiers));
        }

        private void RaiseCaretAndSelectionEvents()
        {
            int pos = Send(SciMsg.SCI_GETCURRENTPOS);
            int selStart = Send(SciMsg.SCI_GETSELECTIONSTART);
            int selEnd = Send(SciMsg.SCI_GETSELECTIONEND);

            if (pos != _lastCaretPos)
            {
                _lastCaretPos = pos;
                var h = CaretMoved;
                if (h != null)
                {
                    int line = Send(SciMsg.SCI_LINEFROMPOSITION, pos);
                    int col = Send(SciMsg.SCI_GETCOLUMN, pos);
                    h(this, new CaretMovedEventArgs(pos, line, col));
                }
            }

            if (selStart != _lastSelStart || selEnd != _lastSelEnd)
            {
                _lastSelStart = selStart;
                _lastSelEnd = selEnd;
                var h = SelectionChanged;
                if (h != null)
                    h(this, new SelectionChangedEventArgs(selStart, selEnd));
            }
        }

        protected virtual void OnCharacterAdded(CharAddedEventArgs e)
        {
            var h = CharacterAdded;
            if (h != null) h(this, e);
        }

        private static string PtrToUtf8String(IntPtr ptr)
        {
            if (ptr == IntPtr.Zero) return string.Empty;
            int len = 0;
            while (Marshal.ReadByte(ptr, len) != 0) len++;
            if (len == 0) return string.Empty;
            var bytes = new byte[len];
            Marshal.Copy(ptr, bytes, 0, len);
            return Encoding.UTF8.GetString(bytes);
        }

        #endregion

        #region Text API

        /// <summary>Gets or sets the entire document text.</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get
            {
                if (!IsHandleCreated) return string.Empty;
                int length = Send(SciMsg.SCI_GETLENGTH);
                if (length == 0) return string.Empty;

                var bytes = new byte[length + 1];
                unsafe
                {
                    fixed (byte* p = bytes)
                        Send(SciMsg.SCI_GETTEXT, new IntPtr(length + 1), new IntPtr(p));
                }
                return Encoding.UTF8.GetString(bytes, 0, length);
            }
            set
            {
                bool ro = ReadOnly;
                if (ro) ReadOnly = false;
                SendString(SciMsg.SCI_SETTEXT, 0, value ?? string.Empty);
                Send(SciMsg.SCI_EMPTYUNDOBUFFER);
                Send(SciMsg.SCI_SETSAVEPOINT);
                if (ro) ReadOnly = true;
            }
        }

        /// <summary>Length of the document in bytes (UTF-8).</summary>
        [Browsable(false)]
        public int TextLength { get { return Send(SciMsg.SCI_GETLENGTH); } }

        /// <summary>Number of lines in the document.</summary>
        [Browsable(false)]
        public int LineCount { get { return Send(SciMsg.SCI_GETLINECOUNT); } }

        /// <summary>Gets or sets the caret position (byte offset).</summary>
        [Browsable(false)]
        public int CaretPosition
        {
            get { return Send(SciMsg.SCI_GETCURRENTPOS); }
            set { Send(SciMsg.SCI_GOTOPOS, value); }
        }

        /// <summary>Zero-based line the caret is on.</summary>
        [Browsable(false)]
        public int CurrentLine
        {
            get { return Send(SciMsg.SCI_LINEFROMPOSITION, CaretPosition); }
        }

        /// <summary>Zero-based column of the caret (tabs expanded).</summary>
        [Browsable(false)]
        public int CurrentColumn
        {
            get { return Send(SciMsg.SCI_GETCOLUMN, CaretPosition); }
        }

        /// <summary>Gets or sets the selection start position.</summary>
        [Browsable(false)]
        public int SelectionStart
        {
            get { return Send(SciMsg.SCI_GETSELECTIONSTART); }
            set { Send(SciMsg.SCI_SETSELECTIONSTART, value); }
        }

        /// <summary>Gets or sets the selection end position.</summary>
        [Browsable(false)]
        public int SelectionEnd
        {
            get { return Send(SciMsg.SCI_GETSELECTIONEND); }
            set { Send(SciMsg.SCI_SETSELECTIONEND, value); }
        }

        /// <summary>Currently selected text (main selection).</summary>
        [Browsable(false)]
        public string SelectedText
        {
            get
            {
                int len = Send(SciMsg.SCI_GETSELTEXT, 0, 0);
                if (len <= 1) return string.Empty;
                var bytes = new byte[len + 1];
                unsafe
                {
                    fixed (byte* p = bytes)
                        Send(SciMsg.SCI_GETSELTEXT, IntPtr.Zero, new IntPtr(p));
                }
                int actual = Array.IndexOf(bytes, (byte)0);
                if (actual < 0) actual = bytes.Length;
                return Encoding.UTF8.GetString(bytes, 0, actual);
            }
        }

        /// <summary>Gets or sets read-only mode.</summary>
        [DefaultValue(false)]
        [Description("Prevents the user from modifying the document.")]
        public bool ReadOnly
        {
            get { return Send(SciMsg.SCI_GETREADONLY) != 0; }
            set { Send(SciMsg.SCI_SETREADONLY, value ? 1 : 0); }
        }

        /// <summary>True when the document has unsaved changes.</summary>
        [Browsable(false)]
        public bool IsModified { get { return Send(SciMsg.SCI_GETMODIFY) != 0; } }

        /// <summary>Gets or sets the line-ending mode used for new lines.</summary>
        [Browsable(false)]
        public EolMode EolMode
        {
            get { return (EolMode)Send(SciMsg.SCI_GETEOLMODE); }
            set { Send(SciMsg.SCI_SETEOLMODE, (int)value); }
        }

        /// <summary>Selects the given range and scrolls it into view.</summary>
        public void SetSelection(int anchor, int caret)
        {
            Send(SciMsg.SCI_SETSEL, anchor, caret);
        }

        /// <summary>Selects the entire document.</summary>
        public void SelectAll() { Send(SciMsg.SCI_SELECTALL); }

        /// <summary>Removes the selection, leaving the caret at the anchor.</summary>
        public void ClearSelection() { Send(SciMsg.SCI_SETEMPTYSELECTION, CaretPosition); }

        /// <summary>Inserts text at the given position without moving the caret.</summary>
        public void InsertText(int position, string text)
        {
            SendString(SciMsg.SCI_INSERTTEXT, position, text ?? string.Empty);
        }

        /// <summary>Appends text at the end of the document.</summary>
        public void AppendText(string text)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(text ?? string.Empty);
            unsafe
            {
                fixed (byte* p = bytes)
                    Send(SciMsg.SCI_APPENDTEXT, new IntPtr(bytes.Length), new IntPtr(p));
            }
        }

        /// <summary>Replaces the current selection with the given text.</summary>
        public void ReplaceSelection(string text)
        {
            SendString(SciMsg.SCI_REPLACESEL, 0, text ?? string.Empty);
        }

        /// <summary>Deletes a range of the document.</summary>
        public void DeleteRange(int position, int length)
        {
            Send(SciMsg.SCI_DELETERANGE, position, length);
        }

        /// <summary>Returns the text of the given zero-based line (without EOL trimming).</summary>
        public string GetLineText(int line)
        {
            int len = Send(SciMsg.SCI_LINELENGTH, line);
            if (len <= 0) return string.Empty;
            var bytes = new byte[len + 1];
            unsafe
            {
                fixed (byte* p = bytes)
                    Send(SciMsg.SCI_GETLINE, new IntPtr(line), new IntPtr(p));
            }
            return Encoding.UTF8.GetString(bytes, 0, len);
        }

        /// <summary>Moves the caret to the start of a zero-based line and scrolls it into view.</summary>
        public void GoToLine(int line)
        {
            line = Math.Max(0, Math.Min(line, LineCount - 1));
            Send(SciMsg.SCI_ENSUREVISIBLEENFORCEPOLICY, line);
            Send(SciMsg.SCI_GOTOLINE, line);
            Focus();
        }

        /// <summary>Moves the caret to a byte position and scrolls it into view.</summary>
        public void GoToPosition(int position)
        {
            Send(SciMsg.SCI_GOTOPOS, position);
        }

        /// <summary>Scrolls the view so the caret is visible.</summary>
        public void ScrollToCaret()
        {
            Send(SciMsg.SCI_SCROLLCARET);
        }

        /// <summary>Returns the byte position at the start of a line.</summary>
        public int PositionFromLine(int line) { return Send(SciMsg.SCI_POSITIONFROMLINE, line); }

        /// <summary>Returns the zero-based line containing a byte position.</summary>
        public int LineFromPosition(int position) { return Send(SciMsg.SCI_LINEFROMPOSITION, position); }

        /// <summary>Returns the word under (or adjacent to) the given position.</summary>
        public string GetWordAt(int position)
        {
            int start = Send(SciMsg.SCI_WORDSTARTPOSITION, position, 1);
            int end = Send(SciMsg.SCI_WORDENDPOSITION, position, 1);
            if (end <= start) return string.Empty;
            return GetTextRange(start, end - start);
        }

        /// <summary>Returns an arbitrary range of document text.</summary>
        public string GetTextRange(int position, int length)
        {
            if (length <= 0) return string.Empty;
            int docLen = TextLength;
            if (position < 0) position = 0;
            if (position + length > docLen) length = docLen - position;
            if (length <= 0) return string.Empty;

            // Use the target + SCI_GETTEXTRANGE-free approach: read via GETTEXT of line
            // ranges is awkward, so use Sci_TextRange struct.
            var bytes = new byte[length + 1];
            var range = new Sci_TextRange
            {
                chrg = new Sci_CharacterRange { cpMin = position, cpMax = position + length }
            };
            unsafe
            {
                fixed (byte* p = bytes)
                {
                    range.lpstrText = new IntPtr(p);
                    IntPtr rangePtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(Sci_TextRange)));
                    try
                    {
                        Marshal.StructureToPtr(range, rangePtr, false);
                        Send(SciMsg.SCI_GETTEXTRANGE, IntPtr.Zero, rangePtr);
                    }
                    finally
                    {
                        Marshal.FreeHGlobal(rangePtr);
                    }
                }
            }
            return Encoding.UTF8.GetString(bytes, 0, length);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Sci_CharacterRange
        {
            public int cpMin;
            public int cpMax;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Sci_TextRange
        {
            public Sci_CharacterRange chrg;
            public IntPtr lpstrText;
        }

        #endregion

        #region Undo / redo / clipboard

        /// <summary>True when an undo step is available.</summary>
        [Browsable(false)]
        public bool CanUndo { get { return Send(SciMsg.SCI_CANUNDO) != 0; } }

        /// <summary>True when a redo step is available.</summary>
        [Browsable(false)]
        public bool CanRedo { get { return Send(SciMsg.SCI_CANREDO) != 0; } }

        /// <summary>True when the clipboard content can be pasted.</summary>
        [Browsable(false)]
        public bool CanPaste { get { return Send(SciMsg.SCI_CANPASTE) != 0; } }

        public void Undo() { Send(SciMsg.SCI_UNDO); }
        public void Redo() { Send(SciMsg.SCI_REDO); }
        public void Cut() { Send(SciMsg.SCI_CUT); }
        public void Copy() { Send(SciMsg.SCI_COPY); }
        public void Paste() { Send(SciMsg.SCI_PASTE); }
        /// <summary>Deletes the selection (or the character right of the caret).</summary>
        public void DeleteSelection() { Send(SciMsg.SCI_CLEAR); }

        /// <summary>Clears all text and the undo history.</summary>
        public void ClearAll()
        {
            bool ro = ReadOnly;
            if (ro) ReadOnly = false;
            Send(SciMsg.SCI_CLEARALL);
            Send(SciMsg.SCI_EMPTYUNDOBUFFER);
            if (ro) ReadOnly = true;
        }

        /// <summary>Discards the undo history.</summary>
        public void EmptyUndoBuffer() { Send(SciMsg.SCI_EMPTYUNDOBUFFER); }

        /// <summary>Marks the current state as the saved state (clears IsModified).</summary>
        public void SetSavePoint() { Send(SciMsg.SCI_SETSAVEPOINT); }

        /// <summary>Groups subsequent edits into a single undo step until disposed.</summary>
        public IDisposable BeginUndoAction()
        {
            Send(SciMsg.SCI_BEGINUNDOACTION);
            return new UndoActionScope(this);
        }

        private sealed class UndoActionScope : IDisposable
        {
            private ScintillaEditor _owner;
            public UndoActionScope(ScintillaEditor owner) { _owner = owner; }
            public void Dispose()
            {
                var o = _owner;
                _owner = null;
                if (o != null && !o._disposed)
                    o.Send(SciMsg.SCI_ENDUNDOACTION);
            }
        }

        #endregion

        #region Brace matching

        private bool _braceMatchingEnabled = true;

        /// <summary>Enables automatic highlighting of matching braces at the caret.</summary>
        [DefaultValue(true)]
        [Description("Highlights the brace pair surrounding the caret.")]
        public bool BraceMatching
        {
            get { return _braceMatchingEnabled; }
            set { _braceMatchingEnabled = value; }
        }

        private void UpdateBraceHighlight()
        {
            if (!_braceMatchingEnabled) return;

            int caret = Send(SciMsg.SCI_GETCURRENTPOS);
            int bracePos = SciMsg.INVALID_POSITION;

            // Look at the char before the caret first, then at the caret.
            if (caret > 0 && IsBrace(Send(SciMsg.SCI_GETCHARAT, caret - 1)))
                bracePos = caret - 1;
            else if (IsBrace(Send(SciMsg.SCI_GETCHARAT, caret)))
                bracePos = caret;

            if (bracePos == SciMsg.INVALID_POSITION)
            {
                Send(SciMsg.SCI_BRACEHIGHLIGHT, SciMsg.INVALID_POSITION, SciMsg.INVALID_POSITION);
                return;
            }

            int match = Send(SciMsg.SCI_BRACEMATCH, bracePos, 0);
            if (match == SciMsg.INVALID_POSITION)
                Send(SciMsg.SCI_BRACEBADLIGHT, bracePos);
            else
                Send(SciMsg.SCI_BRACEHIGHLIGHT, bracePos, match);
        }

        private static bool IsBrace(int ch)
        {
            switch (ch)
            {
                case '(': case ')':
                case '[': case ']':
                case '{': case '}':
                case '<': case '>':
                    return true;
                default:
                    return false;
            }
        }

        #endregion
    }
}
