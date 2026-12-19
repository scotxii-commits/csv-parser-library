# CSV Parser Library (C#)

> **Self-made demo / sample project** — built by me to demonstrate C#
> skills. It is not client work, and the sample data is invented.
>
> **Honesty note:** this code was written in an environment without a C#
> compiler (no dotnet/csc/mono available there), so it was **not compiled
> or run by me** before publishing. It targets .NET 8 and uses only the
> standard library; run the self-test below to verify on your machine.

A robust CSV parser written from scratch (state machine, no regex, no
`string.Split` shortcuts). Naive splitting breaks on real-world CSV;
this handles:

- Quoted fields with **embedded commas** — `"Smith, John"`
- **Embedded newlines** inside quoted fields
- **Escaped quotes** — `"Said ""hello"" twice"`
- CRLF and LF line endings, empty fields, trailing newline
- Unterminated quotes throw `FormatException` instead of silently
  producing garbage
- Writing CSV back with correct quoting/escaping (`ToCsv`), with a
  write→parse round-trip test

## API

```csharp
List<string[]> rows = CsvParser.Parse(text);
List<Dictionary<string, string>> records = CsvParser.ParseWithHeader(text);
string csv = CsvParser.ToCsv(rows);
```

## Run

```bash
dotnet run                 # parse sample.csv and print records
dotnet run -- --self-test  # assertion tests (quotes, newlines, round-trip, errors)
```

See `sample.csv` and `sample_output.txt` for the demo input/output.

## Limitations

Comma delimiter only (no auto-detection), whole input parsed in memory.
