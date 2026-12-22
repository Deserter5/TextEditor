namespace TextEditor
{
    public interface IObserver
    {
        void Update(TextChangeEventArgs args);
    }
}