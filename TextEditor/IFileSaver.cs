namespace TextEditor
{
    public interface IFileSaver
    {
        void Save(string filePath, string content);
    }
}