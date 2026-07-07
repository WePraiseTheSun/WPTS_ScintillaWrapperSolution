using System;
using System.Windows.Forms;
using ScintillaWrapper.Interop;

namespace ScintillaDemo
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (s, e) => ShowFatal(e.Exception);
            AppDomain.CurrentDomain.UnhandledException +=
                (s, e) => ShowFatal(e.ExceptionObject as Exception);

            try
            {
                // Fail fast with a helpful message if the native engine is missing.
                NativeLoader.EnsureLoaded();
            }
            catch (ScintillaLoadException ex)
            {
                MessageBox.Show(ex.Message, "Scintilla engine not found",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }

        private static void ShowFatal(Exception ex)
        {
            MessageBox.Show("An unexpected error occurred:\r\n\r\n" +
                            (ex != null ? ex.ToString() : "(unknown)"),
                            "Scintilla Demo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
