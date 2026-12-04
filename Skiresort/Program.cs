var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/huette", () =>
{
    var csvPath = Path.Combine(AppContext.BaseDirectory, "ski-hütte.csv");
    var lines = File.ReadAllLines(csvPath);
    var rows = lines.Skip(1)
        .Where(line => !string.IsNullOrWhiteSpace(line))
        .Select(ParseCsvRow)
        .Select(fields =>
        {
            if (fields.Length != 4)
            {
                throw new InvalidDataException("Jede CSV-Zeile muss genau vier Spalten enthalten.");
            }

            return new HutteData(fields[0], fields[1], fields[2], fields[3]);
        });

    return Results.Ok(rows);
});

app.MapSemicolonCsv("/api/restaurant", "Restaurant.csv");

app.Run();

static string[] ParseCsvRow(string line)
{
    var fields = new List<string>();
    var field = new System.Text.StringBuilder();
    var insideQuotes = false;

    for (var index = 0; index < line.Length; index++)
    {
        var character = line[index];

        if (character == '"')
        {
            if (insideQuotes && index + 1 < line.Length && line[index + 1] == '"')
            {
                field.Append('"');
                index++;
            }
            else
            {
                insideQuotes = !insideQuotes;
            }
        }
        else if (character == ',' && !insideQuotes)
        {
            fields.Add(field.ToString().Trim());
            field.Clear();
        }
        else
        {
            field.Append(character);
        }
    }

    if (insideQuotes)
    {
        throw new InvalidDataException("Eine CSV-Zeile enthält ein nicht geschlossenes Anführungszeichen.");
    }

    fields.Add(field.ToString().Trim());
    return fields.ToArray();
}

record HutteData(string Essen, string Getranke, string Platz, string Personal);
