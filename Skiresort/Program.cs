var builder = WebApplication.CreateBuilder(args); // Bereitet den Webserver mit den Startargumenten vor.
var app = builder.Build(); // Erstellt die Webanwendung.

app.UseDefaultFiles(); // Sucht bei / nach einer Startseite wie index.html.
app.UseStaticFiles(); // Liefert Dateien aus wwwroot an den Browser.

// Path.Combine verbindet den Projektordner mit dem Dateinamen für jeden Bereich.
var restaurant = new Restaurant(Path.Combine(app.Environment.ContentRootPath, "Restaurant.csv"));
var skiverleih = new Skiverleih(Path.Combine(app.Environment.ContentRootPath, "ski-verleih.csv"));
var skihuetten = new Skihuetten(Path.Combine(app.Environment.ContentRootPath, "skihütten.csv"));

app.MapGet("/restaurant", restaurant.AlleRestaurants); // Bei GET /restaurant ruft der Server AlleRestaurants auf.
app.MapGet("/skiverleih", skiverleih.AlleSkiverleih);
app.MapGet("/skihuetten", skihuetten.AlleSkihuetten);

// Bei POST /restaurant bekommt RestaurantAnlegen die JSON-Daten.
app.MapPost("/restaurant", restaurant.RestaurantAnlegen);
app.MapPost("/skiverleih", skiverleih.SkiverleihAnlegen);
app.MapPost("/skihuetten", skihuetten.SkihuettenAnlegen);

app.Run(); // Startet den Server und wartet auf Anfragen.
