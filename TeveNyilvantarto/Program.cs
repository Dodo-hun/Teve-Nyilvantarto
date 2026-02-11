using Microsoft.EntityFrameworkCore;
using TeveNyilvantarto;
using static TeveNyilvantarto.Functions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<CamelDbContext>(options =>
    options.UseSqlite("Data Source=tevek.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOpenApi();


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CamelDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapGet("/", () => Results.Redirect("/swagger/index.html")).ExcludeFromDescription();

app.MapPost(BaseRoute, Post)
    .WithName("CreateCamel")
    .WithSummary("Új teve létrehozása.")
    .WithDescription("Létrehoz egy új tevét. A púpok száma csak 1 vagy 2 lehet.")
    .Produces<Camel>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest);

app.MapGet(BaseRoute, Get)
    .WithName("GetAllCamels") 
    .WithSummary("Az összes teve listázása.")
    .WithDescription("Visszaadja az adatbázisban található összes teve adatait JSON formátumban.") 
    .Produces<List<Camel>>(StatusCodes.Status200OK);

app.MapGet(BaseRoute+"/{id}", GetOne)
    .WithName("GetOneCamel")
    .WithSummary("Egy tevét add vissza.")
    .WithDescription("Visszaad egy tevét id alapján, ha nincs a adatbázisban akkor 404 Hibaüzenetet ad.")
    .Produces<Camel>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

app.MapPut(BaseRoute+"/{id}", Put)
    .WithName("PutCamel")
    .WithSummary("Egy tevét módosít.")
    .WithDescription("Egy teve adatait módosítja id alapján, ha nincs a adatbázisban akkor 404 Hibaüzenetet ad.")
    .Produces<Camel>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound)
    .Produces(StatusCodes.Status400BadRequest);

app.MapDelete(BaseRoute+"/{id}", Delete)
    .WithName("DeleteOne")
    .WithSummary("Egy tevét töröl.")
    .WithDescription("Töröl egy tevét id alapján, ha nincs a adatbázisban akkor 404 Hibaüzenetet ad.")
    .Produces(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

app.Run();