using System.Text.Json; // Damit können wir JsonElement verwenden.

class Restaurant(string pfad) // Program.cs übergibt hier den Pfad zur CSV.
{
    private readonly object datei = new(); // GET und POST verwenden dieses Objekt als gemeinsame Sperre.

    public IResult AlleRestaurants() // IResult steht für die HTTP-Antwort an den Client.
    {
        string[] zeilen;
        lock (datei) // Solange dieser Block läuft, muss der andere Zugriff warten.
        {
            zeilen = File.ReadAllLines(pfad); // Jede Zeile wird ein eigener Text im Array.
        }
        var liste = new List<object>(); // Hier sammeln wir die Datensätze für die Antwort.

        for (int i = 1; i < zeilen.Length; i++) // i startet bei 1, damit wir die Kopfzeile überspringen.
        {
            if (string.IsNullOrWhiteSpace(zeilen[i])) continue; // Bei einer leeren Zeile geht es zur nächsten weiter.

            string[] felder = zeilen[i].Split(';'); // Zerlegt „Almhuette;Talstation;80“ in drei Texte.
            liste.Add(new // Fügt für diese Zeile ein neues Objekt zur Liste hinzu.
            {
                name = felder[0], // 1. Spalte, im Beispiel „Almhuette“.
                standort = felder[1], // 2. Spalte, im Beispiel „Talstation“.
                anzahlPlaetze = felder[2] // 3. Spalte, im Beispiel „80“.
            });
        }

        return Results.Json(liste); // 200 OK mit der Liste als JSON. Ohne Daten kommt [] zurück.
    }

    public IResult RestaurantAnlegen(JsonElement daten) // JsonElement enthält die JSON-Daten der POST-Anfrage.
    {
        // Csv.LiesText liefert null, wenn ein Feld fehlt, leer ist oder ungültigen Text enthält.
        string? name = Csv.LiesText(daten, "name"); // string? erlaubt auch null, falls der Wert ungültig ist.
        string? standort = Csv.LiesText(daten, "standort");
        string? anzahlPlaetze = Csv.LiesText(daten, "anzahlPlaetze"); // Auch die Anzahl speichern wir als Text.

        // || bedeutet „oder“. Ein einzelnes ungültiges Feld reicht für einen Fehler.
        if (name == null || standort == null || anzahlPlaetze == null)
        {
            // 400 Bad Request beendet die Methode vor dem Speichern.
            return Results.BadRequest("Alle drei Felder müssen Text ohne Semikolon oder Zeilenumbruch enthalten.");
        }

        // Verbindet die drei Texte in der Reihenfolge der CSV-Spalten.
        string zeile = name + ";" + standort + ";" + anzahlPlaetze;
        lock (datei) // Solange dieser Block läuft, muss der andere Zugriff warten.
        {
            Csv.Anhaengen(pfad, zeile); // Hängt die neue Zeile an die vorhandene Datei an.
        }

        // 201 Created gibt den gespeicherten Datensatz zurück.
        return Results.Created("/restaurant", new { name, standort, anzahlPlaetze });
    }
}
