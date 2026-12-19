using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Demo console app + assertion self-tests for CsvParser.
//   dotnet run                -> parse sample.csv and print rows
//   dotnet run -- --self-test -> run assertions
namespace CsvParserLibrary
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Contains("--self-test")) return SelfTest();

            string path = args.Length > 0 ? args[0] : "sample.csv";
            string text = File.Exists(path) ? File.ReadAllText(path) : SampleCsv;
            var records = CsvParser.ParseWithHeader(text);
            Console.WriteLine($"Parsed {records.Count} records from {path}:");
            foreach (var record in records)
                Console.WriteLine("  " + string.Join(" | ",
                    record.Select(kv => $"{kv.Key}={kv.Value}")));
            return 0;
        }

        private const string SampleCsv =
            "name,city,note\r\n" +
            "\"Smith, John\",\"Amman\",\"Said \"\"hello\"\" twice\"\r\n" +
            "\"Multi\nLine\",Irbid,\"comma, inside\"\r\n" +
            "Plain,Zarqa,\r\n";

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception("ASSERT FAILED: " + message);
            Console.WriteLine("PASS: " + message);
        }

        private static int SelfTest()
        {
            var rows = CsvParser.Parse(SampleCsv);
            Assert(rows.Count == 4, "header + 3 records (embedded newline not a row)");
            Assert(rows[1][0] == "Smith, John", "quoted field with embedded comma");
            Assert(rows[1][2] == "Said \"hello\" twice", "escaped double quotes");
            Assert(rows[2][0] == "Multi\nLine", "embedded newline inside quotes");
            Assert(rows[2][2] == "comma, inside", "comma inside quoted note");
            Assert(rows[3][2] == "", "empty trailing field");
            Assert(rows[0].SequenceEqual(new[] { "name", "city", "note" }), "header row");

            var records = CsvParser.ParseWithHeader(SampleCsv);
            Assert(records.Count == 3 && records[0]["city"] == "Amman",
                   "ParseWithHeader maps columns");

            // Round-trip: write then parse again, values must survive.
            string written = CsvParser.ToCsv(rows);
            var reparsed = CsvParser.Parse(written);
            Assert(reparsed.Count == rows.Count &&
                   reparsed.Zip(rows, (a, b) => a.SequenceEqual(b)).All(x => x),
                   "write/parse round-trip preserves all fields");

            Assert(CsvParser.Parse("").Count == 0, "empty input -> no rows");
            Assert(CsvParser.Parse("a,b\n1,2\n").Count == 2,
                   "trailing newline adds no phantom row");
            Assert(CsvParser.Parse("a,,c")[0][1] == "", "empty middle field");

            bool threw = false;
            try { CsvParser.Parse("\"unterminated"); }
            catch (FormatException) { threw = true; }
            Assert(threw, "unterminated quote throws FormatException");

            Console.WriteLine("ALL SELF-TESTS PASSED");
            return 0;
        }
    }
}
