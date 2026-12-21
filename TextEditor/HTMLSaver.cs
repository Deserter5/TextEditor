using System;
using System.IO;
using System.Net;
using System.Text;

namespace TextEditor
{
    public class HTMLSaver : IFileSaver
    {
        public void Save(string filePath, string content)
        {
            string[] paragraphs = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
            StringBuilder builder = new StringBuilder();
            builder.AppendLine("<!DOCTYPE html>");
            builder.AppendLine("<html>");
            builder.AppendLine("<head>");
            builder.AppendLine("<meta charset=\"UTF-8\">");
            builder.AppendLine("</head>");
            builder.AppendLine("<body>");

            foreach (string paragraph in paragraphs)
            {
                builder.AppendLine($"<p>{WebUtility.HtmlEncode(paragraph)}</p>");
            }

            builder.AppendLine("</body>");
            builder.AppendLine("</html>");

            File.WriteAllText(filePath, builder.ToString(), Encoding.UTF8);
        }
    }
}