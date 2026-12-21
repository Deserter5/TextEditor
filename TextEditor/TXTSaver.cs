using System.IO;
using System.Text;

namespace TextEditor
{
    public class TXTSaver : IFileSaver
    {
        public void Save(string filePath, string content)
        {
            File.WriteAllText(filePath, content, Encoding.UTF8);
        }
    }
}