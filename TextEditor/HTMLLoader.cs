using System;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

namespace TextEditor
{
    public class HTMLLoader : IFileLoader
    {
        public string Load(string filePath)
        {
            string rawHtml = File.ReadAllText(filePath, Encoding.UTF8);

            string processed = Regex.Replace(rawHtml, @"<head\b[^>]*>.*?</head>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            processed = Regex.Replace(processed, @"<script\b[^>]*>.*?</script>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            processed = Regex.Replace(processed, @"<style\b[^>]*>.*?</style>", string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);
            processed = Regex.Replace(processed, @"<br\s*/?>", Environment.NewLine, RegexOptions.IgnoreCase);
            processed = Regex.Replace(processed, @"</p\s*>", Environment.NewLine, RegexOptions.IgnoreCase);
            processed = Regex.Replace(processed, @"<p\b[^>]*>", string.Empty, RegexOptions.IgnoreCase);
            processed = Regex.Replace(processed, @"<[^>]+>", string.Empty);
            processed = WebUtility.HtmlDecode(processed);
            processed = Regex.Replace(processed, @"(\r\n|\r|\n)+", Environment.NewLine);

            return processed.Trim();
        }
    }
}