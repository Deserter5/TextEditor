using System.IO;
using System.Text;

namespace TextEditor
{
    public class TXTLoader : IFileLoader
    {
        public string Load(string filePath)
        {
            return File.ReadAllText(filePath, Encoding.UTF8);
        }
    }
}