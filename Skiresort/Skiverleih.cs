using System.Text.Json; // Damit können wir JsonElement verwenden.

class Skiverleih(string pfad) // Program.cs übergibt hier den Pfad zur CSV.
{
    public IResult AlleSkiverleih() // IResult steht für die HTTP-Antwort an den Client.
    {
        string[] zeilen = File.ReadAllLines(pfad); // Jede CSV-Zeile ist ein eigener Text im Array.
        var liste = new List<object>(); // Hier sammeln wir die Datensätze für die Antwort.

        for (int i = 1; i < zeilen.Length; i++) // i startet bei 1, damit wir die Kopfzeile überspringen.
        {
            // Bei einer leeren Zeile geht es zur nächsten weiter.
            if (string.IsNullOrWhiteSpace(zeilen[i])) continue;

            string[] felder = zeilen[i].Split(';'); // Zerlegt „Alpin;8;50“ in drei Texte.
            liste.Add(new // Fügt für diese Zeile ein neues Objekt zur Liste hinzu.
            {
                ski = felder[0], // 1. Spalte, im Beispiel „Alpin“.
                zustand = felder[1], // 2. Spalte, im Beispiel „8“.
                preis = felder[2] // 3. Spalte, im Beispiel „50“.
            });
        }

        return Results.Json(liste); // 200 OK mit der Liste als JSON. Ohne Daten kommt [] zurück.
    }

    public IResult SkiverleihAnlegen(JsonElement daten) // JsonElement enthält die JSON-Daten der POST-Anfrage.
    {
        string? ski = Csv.LiesText(daten, "ski"); // string? erlaubt auch null, falls der Wert ungültig ist.
        string? zustand = Csv.LiesText(daten, "zustand");
        string? preis = Csv.LiesText(daten, "preis"); // Auch den Preis speichern wir als Text.

        // || bedeutet „oder“. Ein einziges ungültiges Feld reicht für einen Fehler.
        if (ski == null || zustand == null || preis == null)
        {
            // 400 Bad Request beendet die Methode vor dem Speichern.
            return Results.BadRequest("Alle drei Felder müssen Text ohne Semikolon oder Zeilenumbruch enthalten.");
        }

        // Verbindet die drei Felder mit Semikolons und hängt die Zeile an.
        Csv.Anhaengen(pfad, ski + ";" + zustand + ";" + preis);
        // 201 Created gibt den gespeicherten Datensatz als JSON zurück.
        return Results.Created("/skiverleih", new { ski, zustand, preis });
    }
}
