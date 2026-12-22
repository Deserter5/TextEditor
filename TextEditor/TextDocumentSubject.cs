using System.Collections.Generic;

namespace TextEditor
{
    public class TextDocumentSubject : ISubject
    {
        private readonly List<IObserver> observers = new List<IObserver>();
        private string previousText = string.Empty;
        private string currentText = string.Empty;

        public string CurrentFilePath { get; private set; }
        public IFileFactory CurrentFactory { get; private set; }

        public void Attach(IObserver observer)
        {
            if (observer != null && !observers.Contains(observer))
            {
                observers.Add(observer);
            }
        }

        public void Detach(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void Notify()
        {
            TextChangeEventArgs args = new TextChangeEventArgs(previousText, currentText, CurrentFilePath, CurrentFactory);
            foreach (IObserver observer in observers)
            {
                observer.Update(args);
            }
        }

        public void ResetDocument(string text, string filePath, IFileFactory factory)
        {
            previousText = text ?? string.Empty;
            currentText = text ?? string.Empty;
            CurrentFilePath = filePath;
            CurrentFactory = factory;
        }

        public void SetFileContext(string filePath, IFileFactory factory)
        {
            CurrentFilePath = filePath;
            CurrentFactory = factory;
        }

        public void UpdateText(string newText)
        {
            previousText = currentText;
            currentText = newText ?? string.Empty;
            Notify();
        }
    }
}