using System.Text.Json;

class Skiverleih(string pfad)
{
    private readonly object datei = new();

    public IResult AlleSkiverleih()
    {
        string[] zeilen;
        lock (datei)
        {
            zeilen = File.ReadAllLines(pfad);
        }
        var liste = new List<object>();

        // Zeile 0 enthält die Spaltennamen.
        for (int i = 1; i < zeilen.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(zeilen[i])) continue;

            string[] felder = zeilen[i].Split(';');
            liste.Add(new
            {
                ski = felder[0],
                zustand = felder[1],
                preis = felder[2]
            });
        }

        return Results.Json(liste);
    }

    public IResult SkiverleihAnlegen(JsonElement daten)
    {
        string? ski = Csv.LiesText(daten, "ski");
        string? zustand = Csv.LiesText(daten, "zustand");
        string? preis = Csv.LiesText(daten, "preis");

        if (ski == null || zustand == null || preis == null)
        {
            return Results.BadRequest("Alle drei Felder müssen Text ohne Semikolon oder Zeilenumbruch enthalten.");
        }

        string zeile = ski + ";" + zustand + ";" + preis;
        lock (datei)
        {
            Csv.Anhaengen(pfad, zeile);
        }

        return Results.Created("/skiverleih", new { ski, zustand, preis });
    }
}
