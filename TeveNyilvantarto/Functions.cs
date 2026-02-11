using Microsoft.EntityFrameworkCore;

namespace TeveNyilvantarto;

public static class Functions
{
    public const string BaseRoute = "/api/camels";
    public static async Task<IResult> Post(Camel camel, CamelDbContext db)
    {
        if (camel.HumpCount != 1 && camel.HumpCount != 2)
        {
            return Results.BadRequest("A teve púpja csak 1 vagy 2 lehet!");
        }
        db.Camels.Add(camel);
        await db.SaveChangesAsync();
        return Results.Created($"{BaseRoute}/{camel.Id}", camel);
    }
    public static async Task<IResult> Get(CamelDbContext db)
    {
        return Results.Ok(await db.Camels.ToListAsync());
    }
    public static async Task<IResult> GetOne(CamelDbContext db, int id)
    {
        Camel? camel = await db.Camels.FindAsync(id);
        if (camel == null)
        {
            return Results.NotFound();
        }
        
        return Results.Ok(camel);
    }
    public static async Task<IResult> Put(CamelDbContext db, int id, Camel inputCamel)
    {
        Camel? existingCamel = await db.Camels.FindAsync(id);
        if (existingCamel == null) return Results.NotFound();
        existingCamel.Name = inputCamel.Name;
        existingCamel.Color = inputCamel.Color;
        existingCamel.LastFed = inputCamel.LastFed;

        if (inputCamel.HumpCount == 1 || inputCamel.HumpCount == 2)
        {
            existingCamel.HumpCount = inputCamel.HumpCount;
        }
        else
        {
            return Results.BadRequest("A teve púpja csak 1 vagy 2 lehet!");
        }
        
        await db.SaveChangesAsync();
        return Results.Ok(existingCamel);
    }
    public static async Task<IResult> Delete(CamelDbContext db, int id)
    {
        Camel? delCamel = await db.Camels.FindAsync(id);

        if (delCamel == null) return Results.NotFound();
        
        db.Camels.Remove(delCamel);
        await db.SaveChangesAsync();
        return Results.Ok();
    }
}