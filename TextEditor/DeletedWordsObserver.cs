using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace TextEditor
{
    public class DeletedWordsObserver : IObserver
    {
        public void Update(TextChangeEventArgs args)
        {
            int previousWordCount = CountWords(args.PreviousText);
            int currentWordCount = CountWords(args.CurrentText);
            int deletedWords = previousWordCount - currentWordCount;

            if (deletedWords > 1)
            {
                MessageBox.Show(
                    $"More than one word has been deleted. Deleted words count: {deletedWords}.",
                    "Observer Notification",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private int CountWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }
            return Regex.Matches(text, @"\b[\w']+\b").Count;
        }
    }
}