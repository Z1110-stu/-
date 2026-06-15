using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ChangchunMetroGIS.Services
{
    public static class CsvReader
    {
        public static List<Dictionary<string, string>> Read(string path)
        {
            var lines = File.ReadAllLines(path, Encoding.UTF8);
            var result = new List<Dictionary<string, string>>();
            if (lines.Length == 0) return result;

            var headers = Split(lines[0]);
            for (var i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var values = Split(lines[i]);
                var row = new Dictionary<string, string>();
                for (var c = 0; c < headers.Count; c++)
                {
                    row[headers[c]] = c < values.Count ? values[c] : string.Empty;
                }
                result.Add(row);
            }
            return result;
        }

        private static List<string> Split(string line)
        {
            var values = new List<string>();
            var sb = new StringBuilder();
            var inQuotes = false;
            for (var i = 0; i < line.Length; i++)
            {
                var ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == ',' && !inQuotes)
                {
                    values.Add(sb.ToString());
                    sb.Length = 0;
                }
                else
                {
                    sb.Append(ch);
                }
            }
            values.Add(sb.ToString());
            return values;
        }
    }
}
