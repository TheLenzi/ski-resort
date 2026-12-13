using System.Text.Json;

class Skihuetten(string pfad)
{
    public IResult AlleSkihuetten()
    {
        string[] zeilen = File.ReadAllLines(pfad);
        var liste = new List<object>();

        // Zeile 0 enthält die Spaltennamen.
        for (int i = 1; i < zeilen.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(zeilen[i])) continue;

            string[] felder = zeilen[i].Split(';');
            liste.Add(new
            {
                huette = felder[0],
                essen = felder[1],
                plaetze = felder[2]
            });
        }

        return Results.Json(liste);
    }

    public IResult SkihuettenAnlegen(JsonElement daten)
    {
        string? huette = Csv.LiesText(daten, "huette");
        string? essen = Csv.LiesText(daten, "essen");
        string? plaetze = Csv.LiesText(daten, "plaetze");

        if (huette == null || essen == null || plaetze == null)
        {
            return Results.BadRequest("Alle drei Felder müssen Text ohne Semikolon oder Zeilenumbruch enthalten.");
        }

        Csv.Anhaengen(pfad, huette + ";" + essen + ";" + plaetze);
        return Results.Created("/skihuetten", new { huette, essen, plaetze });
    }
}
