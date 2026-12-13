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
}
