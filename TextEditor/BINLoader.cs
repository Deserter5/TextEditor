using System.IO;
using System.Text;

namespace TextEditor
{
    public class BINLoader : IFileLoader
    {
        public string Load(string filePath)
        {
            byte[] data = File.ReadAllBytes(filePath);
            return Encoding.UTF8.GetString(data);
        }
    }
}