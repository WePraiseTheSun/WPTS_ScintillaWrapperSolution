using System;
using System.Runtime.InteropServices;

namespace ScintillaWrapper.Interop
{
    /// <summary>Raw Win32 interop used by the wrapper. Internal use only.</summary>
    internal static class NativeMethods
    {
        internal const int WM_NOTIFY = 0x004E;
        internal const int WM_REFLECT = 0x2000;
        internal const int WM_SETFOCUS = 0x0007;
        internal const int WM_PAINT = 0x000F;
        internal const int WM_DESTROY = 0x0002;

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        internal static extern IntPtr LoadLibrary(string lpFileName);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool FreeLibrary(IntPtr hModule);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
        internal static extern IntPtr GetProcAddress(IntPtr hModule, string procName);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <summary>
        /// Scintilla direct-access function obtained via SCI_GETDIRECTFUNCTION.
        /// Bypasses the Windows message queue for maximum performance.
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        internal delegate IntPtr SciFnDirect(IntPtr sciPtr, int msg, IntPtr wParam, IntPtr lParam);
    }

    /// <summary>NMHDR — the standard Win32 notification header.</summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct NMHDR
    {
        public IntPtr hwndFrom;
        public IntPtr idFrom;
        public uint code;
    }

    /// <summary>
    /// SCNotification — Scintilla's notification payload delivered via WM_NOTIFY.
    /// Field layout matches Scintilla.h for both 32-bit and 64-bit builds
    /// (Sci_Position == ptrdiff_t == IntPtr).
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    internal struct SCNotification
    {
        public NMHDR nmhdr;
        public IntPtr position;          // SCN_STYLENEEDED, SCN_MODIFIED, ...
        public int ch;                   // SCN_CHARADDED, SCN_KEY
        public int modifiers;            // SCN_KEY, SCN_DOUBLECLICK, clicks
        public int modificationType;     // SCN_MODIFIED
        public IntPtr text;              // SCN_MODIFIED, SCN_USERLISTSELECTION, ...
        public IntPtr length;            // SCN_MODIFIED
        public IntPtr linesAdded;        // SCN_MODIFIED
        public int message;              // SCN_MACRORECORD
        public IntPtr wParam;            // SCN_MACRORECORD
        public IntPtr lParam;            // SCN_MACRORECORD
        public IntPtr line;              // SCN_MODIFIED, SCN_DOUBLECLICK
        public int foldLevelNow;         // SCN_MODIFIED (fold change)
        public int foldLevelPrev;        // SCN_MODIFIED (fold change)
        public int margin;               // SCN_MARGINCLICK
        public int listType;             // SCN_USERLISTSELECTION
        public int x;                    // SCN_DWELLSTART / SCN_DWELLEND
        public int y;                    // SCN_DWELLSTART / SCN_DWELLEND
        public int token;                // SCN_MODIFIED (SC_MOD_CONTAINER)
        public IntPtr annotationLinesAdded; // SCN_MODIFIED (annotation change)
        public int updated;              // SCN_UPDATEUI
        public int listCompletionMethod; // SCN_AUTOCSELECTION / SCN_AUTOCCOMPLETED
        public int characterSource;      // SCN_CHARADDED
    }
}
