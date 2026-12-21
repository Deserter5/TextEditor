namespace TextEditor
{
    public class HTMLFactory : IFileFactory
    {
        public IFileLoader CreateLoader()
        {
            return new HTMLLoader();
        }

        public IFileSaver CreateSaver()
        {
            return new HTMLSaver();
        }
    }
}