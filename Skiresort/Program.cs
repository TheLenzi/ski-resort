var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

var restaurant = new Restaurant(Path.Combine(app.Environment.ContentRootPath, "Restaurant.csv"));
var skiverleih = new Skiverleih(Path.Combine(app.Environment.ContentRootPath, "ski-verleih.csv"));
var skihuetten = new Skihuetten(Path.Combine(app.Environment.ContentRootPath, "skihütten.csv"));

app.MapGet("/restaurant", restaurant.AlleRestaurants);
app.MapGet("/skiverleih", skiverleih.AlleSkiverleih);
app.MapGet("/skihuetten", skihuetten.AlleSkihuetten);

app.MapPost("/restaurant", restaurant.RestaurantAnlegen);
app.MapPost("/skiverleih", skiverleih.SkiverleihAnlegen);
app.MapPost("/skihuetten", skihuetten.SkihuettenAnlegen);

app.Run();
