using System;
using System.IO;

namespace TextEditor
{
    public static class FileFactoryProvider
    {
        public static IFileFactory GetFactory(string filePath)
        {
            string extension = Path.GetExtension(filePath)?.ToLowerInvariant();
            switch (extension)
            {
                case ".html":
                case ".htm":
                    return new HTMLFactory();
                case ".txt":
                    return new TXTFactory();
                case ".bin":
                    return new BINFactory();
                default:
                    throw new NotSupportedException($"Unsupported file format: {extension}");
            }
        }
    }
}