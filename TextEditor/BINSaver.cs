using System.IO;
using System.Text;

namespace TextEditor
{
    public class BINSaver : IFileSaver
    {
        public void Save(string filePath, string content)
        {
            byte[] data = Encoding.UTF8.GetBytes(content);
            File.WriteAllBytes(filePath, data);
        }
    }
}