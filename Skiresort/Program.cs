var app = WebApplication.CreateBuilder(args).Build(); // Erstellt und konfiguriert die Webanwendung.

// Ohne Bereich bleibt der Browser schwarz.
app.MapGet("/", () => Results.Content("<style>body{background:black}</style>", "text/html"));

string ordner = app.Environment.ContentRootPath; // Der Projektordner ist der Ausgangspunkt für die CSV-Pfade.
// Path.Combine verbindet Ordner und Dateinamen.
var restaurant = new Restaurant(Path.Combine(ordner, "Restaurant.csv"));
var skiverleih = new Skiverleih(Path.Combine(ordner, "ski-verleih.csv"));
var skihuetten = new Skihuetten(Path.Combine(ordner, "skihütten.csv"));

// GET liest die Einträge, POST fügt einen hinzu.
app.MapGet("/restaurant", restaurant.AlleRestaurants); // Bei GET /restaurant ruft der Server AlleRestaurants auf.
app.MapGet("/skiverleih", skiverleih.AlleSkiverleih);
app.MapGet("/skihuetten", skihuetten.AlleSkihuetten);

// Übergibt die gesendeten JSON-Daten an RestaurantAnlegen.
app.MapPost("/restaurant", restaurant.RestaurantAnlegen);
app.MapPost("/skiverleih", skiverleih.SkiverleihAnlegen);
app.MapPost("/skihuetten", skihuetten.SkihuettenAnlegen);

app.Run(); // Startet den Server und wartet auf Anfragen.
