using System.Text.Json;

class Restaurant(string pfad)
{
    private readonly object datei = new();

    public IResult AlleRestaurants()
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
                name = felder[0],
                standort = felder[1],
                anzahlPlaetze = felder[2]
            });
        }

        return Results.Json(liste);
    }

    public IResult RestaurantAnlegen(JsonElement daten)
    {
        string? name = Csv.LiesText(daten, "name");
        string? standort = Csv.LiesText(daten, "standort");
        string? anzahlPlaetze = Csv.LiesText(daten, "anzahlPlaetze");

        if (name == null || standort == null || anzahlPlaetze == null)
        {
            return Results.BadRequest("Alle drei Felder müssen Text ohne Semikolon oder Zeilenumbruch enthalten.");
        }

        string zeile = name + ";" + standort + ";" + anzahlPlaetze;
        lock (datei)
        {
            Csv.Anhaengen(pfad, zeile);
        }

        return Results.Created("/restaurant", new { name, standort, anzahlPlaetze });
    }
}
