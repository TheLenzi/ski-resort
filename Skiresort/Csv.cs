using System.Text.Json;

static class Csv
{
    public static string? LiesText(JsonElement daten, string feld)
    {
        if (daten.ValueKind != JsonValueKind.Object ||
            !daten.TryGetProperty(feld, out var wert) ||
            wert.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        string? text = wert.GetString();
        if (string.IsNullOrWhiteSpace(text) || text.Contains(';') ||
            text.Contains('\n') || text.Contains('\r'))
        {
            return null;
        }

        return text;
    }

    public static void Anhaengen(string pfad, string zeile)
    {
        // Manche CSV-Dateien enden ohne Zeilenumbruch.
        string inhalt = File.ReadAllText(pfad);
        if (!inhalt.EndsWith('\n') && !inhalt.EndsWith('\r'))
        {
            zeile = Environment.NewLine + zeile;
        }

        File.AppendAllText(pfad, zeile + Environment.NewLine);
    }
}
