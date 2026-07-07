using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace ScintillaWrapper.Interop
{
    /// <summary>
    /// Locates and loads the native Scintilla engine.
    /// Supports both the modern split distribution (Scintilla.dll + Lexilla.dll,
    /// as shipped with SciTE 5.x / wscite564.zip) and the legacy combined
    /// SciLexer.dll (Scintilla 3.x / 4.x).
    /// </summary>
    public static class NativeLoader
    {
        private static readonly object SyncRoot = new object();
        private static IntPtr _scintillaModule = IntPtr.Zero;
        private static IntPtr _lexillaModule = IntPtr.Zero;
        private static bool _isLegacySciLexer;
        private static string _loadedScintillaPath;
        private static string _loadedLexillaPath;

        // Lexilla exports:  ILexer5* CreateLexer(const char *name)
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate IntPtr CreateLexerDelegate([MarshalAs(UnmanagedType.LPStr)] string name);

        private static CreateLexerDelegate _createLexer;

        /// <summary>True once the native engine has been loaded.</summary>
        public static bool IsLoaded
        {
            get { lock (SyncRoot) return _scintillaModule != IntPtr.Zero; }
        }

        /// <summary>True when the legacy combined SciLexer.dll is in use.</summary>
        public static bool IsLegacySciLexer
        {
            get { lock (SyncRoot) return _isLegacySciLexer; }
        }

        /// <summary>True when Lexilla.dll was found and CreateLexer is available.</summary>
        public static bool HasLexilla
        {
            get { lock (SyncRoot) return _createLexer != null; }
        }

        /// <summary>Full path of the Scintilla module that was loaded.</summary>
        public static string LoadedScintillaPath
        {
            get { lock (SyncRoot) return _loadedScintillaPath; }
        }

        /// <summary>Full path of the Lexilla module that was loaded (may be null).</summary>
        public static string LoadedLexillaPath
        {
            get { lock (SyncRoot) return _loadedLexillaPath; }
        }

        /// <summary>
        /// Optional explicit directory to search first. Set before the first
        /// <see cref="ScintillaEditor"/> is created if the DLLs are not next
        /// to the executable.
        /// </summary>
        public static string CustomSearchPath { get; set; }

        /// <summary>
        /// Ensures the native engine is loaded, registering the "Scintilla"
        /// window class in this process. Safe to call multiple times.
        /// </summary>
        /// <exception cref="ScintillaLoadException">
        /// No suitable native DLL could be found or loaded.
        /// </exception>
        public static void EnsureLoaded()
        {
            lock (SyncRoot)
            {
                if (_scintillaModule != IntPtr.Zero)
                    return;

                var attempted = new List<string>();

                foreach (string dir in EnumerateSearchDirectories())
                {
                    // Preferred: modern split distribution.
                    string scintilla = Path.Combine(dir, "Scintilla.dll");
                    if (File.Exists(scintilla))
                    {
                        IntPtr module = NativeMethods.LoadLibrary(scintilla);
                        if (module != IntPtr.Zero)
                        {
                            _scintillaModule = module;
                            _loadedScintillaPath = Path.GetFullPath(scintilla);
                            _isLegacySciLexer = false;
                            TryLoadLexilla(dir);
                            return;
                        }
                        attempted.Add(scintilla + " (LoadLibrary error " +
                                      Marshal.GetLastWin32Error() + ")");
                    }
                    else
                    {
                        attempted.Add(scintilla + " (not found)");
                    }

                    // Fallback: legacy combined DLL.
                    string sciLexer = Path.Combine(dir, "SciLexer.dll");
                    if (File.Exists(sciLexer))
                    {
                        IntPtr module = NativeMethods.LoadLibrary(sciLexer);
                        if (module != IntPtr.Zero)
                        {
                            _scintillaModule = module;
                            _loadedScintillaPath = Path.GetFullPath(sciLexer);
                            _isLegacySciLexer = true;
                            return;
                        }
                        attempted.Add(sciLexer + " (LoadLibrary error " +
                                      Marshal.GetLastWin32Error() + ")");
                    }
                    else
                    {
                        attempted.Add(sciLexer + " (not found)");
                    }
                }

                throw new ScintillaLoadException(
                    "Unable to load the native Scintilla engine. Place Scintilla.dll " +
                    "(and Lexilla.dll for syntax highlighting) or the legacy SciLexer.dll " +
                    "next to the application executable, or set NativeLoader.CustomSearchPath. " +
                    "Note: the DLL bitness must match the process (" +
                    (Environment.Is64BitProcess ? "x64" : "x86") + ").\r\n\r\n" +
                    "Locations tried:\r\n  " + string.Join("\r\n  ", attempted));
            }
        }

        /// <summary>
        /// Creates a Lexilla lexer instance for the given lexer name
        /// (for example "cpp", "python", "xml", "hypertext", "sql", "json").
        /// Returns IntPtr.Zero when Lexilla is unavailable or the name is unknown.
        /// </summary>
        public static IntPtr CreateLexer(string lexerName)
        {
            if (string.IsNullOrEmpty(lexerName))
                return IntPtr.Zero;

            lock (SyncRoot)
            {
                EnsureLoaded();
                return _createLexer != null ? _createLexer(lexerName) : IntPtr.Zero;
            }
        }

        private static void TryLoadLexilla(string directory)
        {
            string lexilla = Path.Combine(directory, "Lexilla.dll");
            if (!File.Exists(lexilla))
                return;

            IntPtr module = NativeMethods.LoadLibrary(lexilla);
            if (module == IntPtr.Zero)
                return;

            IntPtr proc = NativeMethods.GetProcAddress(module, "CreateLexer");
            if (proc == IntPtr.Zero)
            {
                NativeMethods.FreeLibrary(module);
                return;
            }

            _lexillaModule = module;
            _loadedLexillaPath = Path.GetFullPath(lexilla);
            _createLexer = (CreateLexerDelegate)Marshal.GetDelegateForFunctionPointer(
                proc, typeof(CreateLexerDelegate));
        }

        private static IEnumerable<string> EnumerateSearchDirectories()
        {
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string arch = Environment.Is64BitProcess ? "x64" : "x86";

            var candidates = new List<string>();

            if (!string.IsNullOrEmpty(CustomSearchPath))
            {
                candidates.Add(CustomSearchPath);
                candidates.Add(Path.Combine(CustomSearchPath, arch));
            }

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            candidates.Add(baseDir);
            candidates.Add(Path.Combine(baseDir, arch));
            candidates.Add(Path.Combine(baseDir, "Native"));
            candidates.Add(Path.Combine(baseDir, "Native", arch));
            candidates.Add(Environment.CurrentDirectory);

            foreach (string c in candidates)
            {
                string full;
                try { full = Path.GetFullPath(c); }
                catch { continue; }

                if (Directory.Exists(full) && seen.Add(full))
                    yield return full;
            }
        }
    }

    /// <summary>Thrown when the native Scintilla engine cannot be loaded.</summary>
    [Serializable]
    public class ScintillaLoadException : Exception
    {
        public ScintillaLoadException(string message) : base(message) { }
        public ScintillaLoadException(string message, Exception inner) : base(message, inner) { }
    }
}
