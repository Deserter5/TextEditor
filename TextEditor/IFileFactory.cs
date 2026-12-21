namespace TextEditor
{
    public interface IFileFactory
    {
        IFileLoader CreateLoader();
        IFileSaver CreateSaver();
    }
}