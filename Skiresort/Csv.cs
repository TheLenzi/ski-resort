using System.Text.Json;

static class Csv // Alle drei Bereiche können die Methoden direkt über Csv aufrufen.
{
    // Während eine Anfrage schreibt, wartet die nächste mit dem Lesen oder Schreiben.
    private static readonly object sperre = new();

    public static string[] LiesZeilen(string pfad)
    {
        lock (sperre) // Nur eine Anfrage darf diese Sperre gleichzeitig halten.
        {
            return File.ReadAllLines(pfad); // Liest alle Zeilen einschließlich der Kopfzeile.
        }
    }

    // Beispiel: Csv.LiesText(daten, "name") liest das Feld „name“ aus der POST-Anfrage.
    // string? erlaubt Text oder null als Rückgabewert.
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
        // Leere Texte und reine Leerzeichen sind ungültig. Semikolons würden neue Spalten erzeugen, Zeilenumbrüche neue Zeilen.
        if (string.IsNullOrWhiteSpace(text) || text.Contains(';') ||
            text.Contains('\n') || text.Contains('\r'))
        {
            return null; // Die aufrufende Methode antwortet dann mit 400 Bad Request.
        }

        return text; // Alle Prüfungen bestanden.
    }

    public static void Anhaengen(string pfad, string zeile)
    {
        lock (sperre) // Nur eine Anfrage darf diese Sperre gleichzeitig halten.
        {
            // Fehlt der letzte Zeilenumbruch, ergänzen wir ihn vor dem neuen Eintrag.
            string inhalt = File.ReadAllText(pfad); // Wir prüfen, wie die Datei endet.
            if (!inhalt.EndsWith('\n') && !inhalt.EndsWith('\r')) // ! bedeutet „nicht“, && bedeutet „und“.
            {
                zeile = Environment.NewLine + zeile; // Trennt den neuen Eintrag vom letzten.
            }

            // Hängt die neue Zeile an und lässt die bisherigen Einträge stehen.
            File.AppendAllText(pfad, zeile + Environment.NewLine);
        }
    }
}
