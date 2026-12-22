using System;
using System.IO;
using System.Windows.Forms;

namespace TextEditor
{
    public class AutoSaveObserver : IObserver
    {
        private readonly Action<string> statusCallback;

        public AutoSaveObserver(Action<string> statusCallback)
        {
            this.statusCallback = statusCallback;
        }

        public void Update(TextChangeEventArgs args)
        {
            int previousLineBreaks = CountLineBreaks(args.PreviousText);
            int currentLineBreaks = CountLineBreaks(args.CurrentText);

            if (currentLineBreaks > previousLineBreaks)
            {
                string targetPath = args.FilePath;
                IFileFactory factory = args.Factory;

                if (string.IsNullOrWhiteSpace(targetPath) || factory == null)
                {
                    targetPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "autosave.txt");
                    factory = new TXTFactory();
                }

                IFileSaver saver = factory.CreateSaver();
                saver.Save(targetPath, args.CurrentText);

                string message = "Data in the file has been updated.";
                statusCallback?.Invoke(message);
                MessageBox.Show(
                    message,
                    "Auto-Save",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private int CountLineBreaks(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return 0;
            }

            int count = 0;
            foreach (char ch in text)
            {
                if (ch == '\n')
                {
                    count++;
                }
            }
            return count;
        }
    }
}