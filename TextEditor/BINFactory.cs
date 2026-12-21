namespace TextEditor
{
    public class BINFactory : IFileFactory
    {
        public IFileLoader CreateLoader()
        {
            return new BINLoader();
        }

        public IFileSaver CreateSaver()
        {
            return new BINSaver();
        }
    }
}