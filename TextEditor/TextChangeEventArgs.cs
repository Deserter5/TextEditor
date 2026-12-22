namespace TextEditor
{
    public class TextChangeEventArgs
    {
        public string PreviousText { get; }
        public string CurrentText { get; }
        public string FilePath { get; }
        public IFileFactory Factory { get; }

        public TextChangeEventArgs(string previousText, string currentText, string filePath, IFileFactory factory)
        {
            PreviousText = previousText;
            CurrentText = currentText;
            FilePath = filePath;
            Factory = factory;
        }
    }
}