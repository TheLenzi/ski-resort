using System.Text.Json;

static class Csv // Alle drei Bereiche können die Methoden direkt über Csv aufrufen.
{
    // Beispiel: Csv.LiesText(daten, "name") sucht das Feld „name“ in den POST-Daten.
    public static string? LiesText(JsonElement daten, string feld)
    {
        // || bedeutet „oder“. Sobald eine Bedingung zutrifft, endet die Prüfung.
        if (daten.ValueKind != JsonValueKind.Object || // Sind die Daten kein JSON-Objekt?
            !daten.TryGetProperty(feld, out var wert) || // Fehlt das Feld? Bei Erfolg steht der Inhalt in wert.
            wert.ValueKind != JsonValueKind.String) // Ist der Inhalt kein Text?
        {
            return null; // Die aufrufende Methode antwortet dann mit 400 Bad Request.
        }

        string? text = wert.GetString(); // Liest den JSON-Wert als C#-Text aus.
        // Leere Texte und reine Leerzeichen sind ungültig. Ein Semikolon würde
        // eine weitere CSV-Spalte erzeugen, ein Zeilenumbruch eine weitere Zeile.
        if (string.IsNullOrWhiteSpace(text) || text.Contains(';') ||
            text.Contains('\n') || text.Contains('\r'))
        {
            return null;
        }

        return text; // Alle Prüfungen bestanden.
    }

    public static void Anhaengen(string pfad, string zeile)
    {
        // Manche CSV-Dateien enden ohne Zeilenumbruch.
        string inhalt = File.ReadAllText(pfad);
        // ! bedeutet „nicht“, && bedeutet „und“. Wir prüfen beide möglichen Zeilenenden.
        if (!inhalt.EndsWith('\n') && !inhalt.EndsWith('\r'))
        {
            zeile = Environment.NewLine + zeile; // Trennt den neuen Eintrag vom letzten.
        }

        // Hängt die Zeile mit einem Zeilenumbruch an und lässt die bisherigen Daten stehen.
        File.AppendAllText(pfad, zeile + Environment.NewLine);
    }
}
