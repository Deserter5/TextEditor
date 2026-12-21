namespace TextEditor
{
    public class TXTFactory : IFileFactory
    {
        public IFileLoader CreateLoader()
        {
            return new TXTLoader();
        }

        public IFileSaver CreateSaver()
        {
            return new TXTSaver();
        }
    }
}