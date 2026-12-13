class Skiverleih(string pfad)
{
    public IResult AlleSkiverleih()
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
                ski = felder[0],
                zustand = felder[1],
                preis = felder[2]
            });
        }

        return Results.Json(liste);
    }
}
