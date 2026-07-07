using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ScintillaDemo
{
    /// <summary>
    /// Maintains a most-recently-used file list persisted to a plain text
    /// file under %APPDATA%\ScintillaDemo.
    /// </summary>
    public class RecentFilesManager
    {
        private const int MaxEntries = 10;
        private readonly string _storePath;
        private readonly List<string> _files = new List<string>();

        public event EventHandler Changed;

        public RecentFilesManager()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ScintillaDemo");
            _storePath = Path.Combine(dir, "recent.txt");
            Load();
        }

        public IReadOnlyList<string> Files { get { return _files.AsReadOnly(); } }

        public void Add(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            try { path = Path.GetFullPath(path); } catch { return; }

            _files.RemoveAll(f => string.Equals(f, path, StringComparison.OrdinalIgnoreCase));
            _files.Insert(0, path);
            while (_files.Count > MaxEntries)
                _files.RemoveAt(_files.Count - 1);

            Save();
            RaiseChanged();
        }

        public void Remove(string path)
        {
            if (_files.RemoveAll(f => string.Equals(f, path, StringComparison.OrdinalIgnoreCase)) > 0)
            {
                Save();
                RaiseChanged();
            }
        }

        public void Clear()
        {
            _files.Clear();
            Save();
            RaiseChanged();
        }

        private void RaiseChanged()
        {
            var h = Changed;
            if (h != null) h(this, EventArgs.Empty);
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(_storePath)) return;
                _files.AddRange(File.ReadAllLines(_storePath)
                                    .Where(l => !string.IsNullOrWhiteSpace(l))
                                    .Take(MaxEntries));
            }
            catch (IOException) { /* non-fatal */ }
            catch (UnauthorizedAccessException) { /* non-fatal */ }
        }

        private void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_storePath));
                File.WriteAllLines(_storePath, _files);
            }
            catch (IOException) { /* non-fatal */ }
            catch (UnauthorizedAccessException) { /* non-fatal */ }
        }
    }
}
