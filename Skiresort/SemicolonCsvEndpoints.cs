using System.Text;
using System.Text.Json;

internal static class SemicolonCsvEndpoints
{
    public static void MapSemicolonCsv(
        this WebApplication app, string route, string fileName)
    {
        var path = Path.Combine(app.Environment.ContentRootPath, fileName);
        var fileLock = new object();

        app.MapGet(route, () =>
        {
            lock (fileLock)
            {
                var lines = File.ReadAllLines(path);
                var columns = lines[0].Split(';');
                var rows = lines.Skip(1)
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line => ToRecord(columns, line.Split(';')))
                    .ToArray();

                return Results.Ok(rows);
            }
        });

        app.MapPost(route, (JsonElement body) =>
        {
            if (body.ValueKind != JsonValueKind.Object)
            {
                return Results.BadRequest("Der Datensatz muss ein JSON-Objekt sein.");
            }

            lock (fileLock)
            {
                var columns = File.ReadLines(path).First().Split(';');
                var values = new List<string>(columns.Length);

                foreach (var column in columns)
                {
                    if (!body.TryGetProperty(column, out var property)
                        || property.ValueKind != JsonValueKind.String
                        || property.GetString() is not { } value
                        || string.IsNullOrWhiteSpace(value)
                        || value.IndexOfAny([';', '\r', '\n']) >= 0)
                    {
                        return Results.BadRequest($"Ungültiger oder fehlender Textwert für „{column}“.");
                    }

                    values.Add(value);
                }

                var record = ToRecord(columns, values);
                AppendRow(path, values);
                return Results.Created(route, record);
            }
        });
    }

    private static Dictionary<string, string> ToRecord(string[] columns, IReadOnlyList<string> values)
    {
        if (columns.Length != values.Count)
        {
            throw new InvalidDataException("Die Anzahl der CSV-Felder stimmt nicht mit der Kopfzeile überein.");
        }

        return columns.Select((column, index) => (column, index))
            .ToDictionary(field => field.column, field => values[field.index]);
    }

    private static void AppendRow(string path, IReadOnlyList<string> values)
    {
        using var stream = File.Open(path, FileMode.Open, FileAccess.ReadWrite);
        stream.Seek(-1, SeekOrigin.End);
        var lastByte = stream.ReadByte();
        using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        if (lastByte != '\n' && lastByte != '\r')
        {
            writer.WriteLine();
        }

        writer.WriteLine(string.Join(';', values));
    }
}
