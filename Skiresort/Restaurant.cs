class Restaurant(string pfad)
{
    public IResult AlleRestaurants()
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
                name = felder[0],
                standort = felder[1],
                anzahlPlaetze = felder[2]
            });
        }

        return Results.Json(liste);
    }
}
