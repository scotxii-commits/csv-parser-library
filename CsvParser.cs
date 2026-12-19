using System;
using System.Collections.Generic;
using System.Text;

// Robust CSV parser library (self-made demo).
// Handles quoted fields, embedded commas, embedded newlines,
// escaped quotes (""), CRLF/LF line endings, and empty fields.
// Also writes CSV with correct quoting/escaping.
namespace CsvParserLibrary
{
    public static class CsvParser
    {
        /// <summary>Parse CSV text into rows of fields.</summary>
        public static List<string[]> Parse(string text)
        {
            var rows = new List<string[]>();
            var row = new List<string>();
            var field = new StringBuilder();
            bool inQuotes = false;
            bool fieldStarted = false; // distinguishes trailing empty row

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"'); // escaped quote
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        field.Append(c); // commas/newlines kept literally
                    }
                }
                else if (c == '"' && field.Length == 0 && !fieldStarted)
                {
                    inQuotes = true;
                    fieldStarted = true;
                }
                else if (c == ',')
                {
                    row.Add(field.ToString());
                    field.Clear();
                    fieldStarted = false;
                }
                else if (c == '\r' || c == '\n')
                {
                    if (c == '\r' && i + 1 < text.Length && text[i + 1] == '\n') i++;
                    row.Add(field.ToString());
                    field.Clear();
                    fieldStarted = false;
                    rows.Add(row.ToArray());
                    row = new List<string>();
                }
                else
                {
                    field.Append(c);
                    fieldStarted = true;
                }
            }
            if (inQuotes)
                throw new FormatException("Unterminated quoted field in CSV input.");
            // Last row without trailing newline.
            if (fieldStarted || field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row.ToArray());
            }
            return rows;
        }

        /// <summary>Parse CSV with a header row into dictionaries.</summary>
        public static List<Dictionary<string, string>> ParseWithHeader(string text)
        {
            var rows = Parse(text);
            var result = new List<Dictionary<string, string>>();
            if (rows.Count == 0) return result;
            var header = rows[0];
            for (int r = 1; r < rows.Count; r++)
            {
                var dict = new Dictionary<string, string>();
                for (int c = 0; c < header.Length; c++)
                    dict[header[c]] = c < rows[r].Length ? rows[r][c] : "";
                result.Add(dict);
            }
            return result;
        }

        /// <summary>Serialize rows back to CSV with correct quoting.</summary>
        public static string ToCsv(IEnumerable<string[]> rows)
        {
            var sb = new StringBuilder();
            foreach (var row in rows)
            {
                for (int i = 0; i < row.Length; i++)
                {
                    if (i > 0) sb.Append(',');
                    sb.Append(Escape(row[i] ?? ""));
                }
                sb.Append("\r\n");
            }
            return sb.ToString();
        }

        private static string Escape(string field)
        {
            bool needsQuotes = field.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0;
            if (!needsQuotes) return field;
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        }
    }
}
