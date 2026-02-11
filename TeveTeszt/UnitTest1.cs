using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Http.HttpResults; 
using TeveNyilvantarto; 
namespace TeveTeszt;

public class CamelTests
{
    // --- SEGÉDFÜGGVÉNY ---
    private CamelDbContext GetInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<CamelDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var db = new CamelDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    // --- TESZTEK ---

    [Fact]
    public async Task Post_SikeresLetrehozas_HaMindenAdatJo()
    {
        var db = GetInMemoryDb();
        var ujTeve = new Camel 
        { 
            Name = "Sanyi", 
            Color = "Barna", 
            HumpCount = 1,
            LastFed = DateTime.Now 
        };

        var eredmeny = await Functions.Post(ujTeve, db);

        var createdResult = Assert.IsType<Created<Camel>>(eredmeny);
        
        Assert.NotNull(createdResult.Value);
        Assert.Equal("Sanyi", createdResult.Value.Name);
        
        Assert.Equal(1, await db.Camels.CountAsync());
    }

    [Fact]
    public async Task Post_Hiba_HaRosszAPupSzama()
    {
        
        var db = GetInMemoryDb();
        var mutansTeve = new Camel 
        { 
            Name = "Csernobil", 
            HumpCount = 3,
            LastFed = DateTime.Now 
        };

        var eredmeny = await Functions.Post(mutansTeve, db);
        
        var badRequest = Assert.IsType<BadRequest<string>>(eredmeny);
        
        Assert.Equal("A teve púpja csak 1 vagy 2 lehet!", badRequest.Value);
        
        Assert.Equal(0, await db.Camels.CountAsync());
    }

    [Fact]
    public async Task Get_VisszaadjaAzOsszesTevet()
    {
        var db = GetInMemoryDb();
        
        db.Camels.Add(new Camel { Name = "Egyeske", HumpCount = 1, LastFed = DateTime.Now });
        db.Camels.Add(new Camel { Name = "Ketteske", HumpCount = 2, LastFed = DateTime.Now });
        await db.SaveChangesAsync();

        var eredmeny = await Functions.Get(db);

        var okResult = Assert.IsType<Ok<List<Camel>>>(eredmeny);
        
        var teveLista = Assert.IsType<List<Camel>>(okResult.Value);
        Assert.Equal(2, teveLista.Count);
    }

    [Fact]
    public async Task GetOne_Sikeres_HaLetezikAzId()
    {
        var db = GetInMemoryDb();
        
        var letezoTeve = new Camel { Name = "Géza", HumpCount = 2, LastFed = DateTime.Now };
        db.Camels.Add(letezoTeve);
        await db.SaveChangesAsync();

        var eredmeny = await Functions.GetOne(db, letezoTeve.Id);

        var okResult = Assert.IsType<Ok<Camel>>(eredmeny);
        Assert.Equal("Géza", okResult.Value?.Name);
    }

    [Fact]
    public async Task GetOne_Hiba_HaNemLetezik()
    {
        var db = GetInMemoryDb();

        var eredmeny = await Functions.GetOne(db, 999);

        Assert.IsType<NotFound>(eredmeny);
    }
[Fact]
    public async Task Put_SikeresModositas()
    {
        var db = GetInMemoryDb();
        var eredeti = new Camel { Name = "Béla", Color = "Barna", HumpCount = 1, LastFed = DateTime.Now };
        db.Camels.Add(eredeti);
        await db.SaveChangesAsync();

        var modositottAdat = new Camel 
        { 
            Name = "Béla a Király",
            Color = "Arany",        
            HumpCount = 1, 
            LastFed = DateTime.Now 
        };

        var eredmeny = await Functions.Put(db, eredeti.Id, modositottAdat);

        var okResult = Assert.IsType<Ok<Camel>>(eredmeny);
        Assert.Equal("Béla a Király", okResult.Value?.Name);
        Assert.Equal("Arany", okResult.Value?.Color);      
        Assert.Equal(1, okResult.Value?.HumpCount);      
    }

    [Fact]
    public async Task Put_Hiba_HaNemLetezikAzId()
    {
        var db = GetInMemoryDb(); 
        var adat = new Camel { Name = "Szellem", HumpCount = 1, LastFed = DateTime.Now };

        var eredmeny = await Functions.Put(db, 100, adat);

        Assert.IsType<NotFound>(eredmeny);
    }

    [Fact]
    public async Task Put_Hiba_HaRosszAPupSzama()
    {
        var db = GetInMemoryDb();
        var teve = new Camel { Name = "Józsi", HumpCount = 1, LastFed = DateTime.Now };
        db.Camels.Add(teve);
        await db.SaveChangesAsync();

        var rosszAdat = new Camel { Name = "Józsi", HumpCount = 5, LastFed = DateTime.Now };

        var eredmeny = await Functions.Put(db, teve.Id, rosszAdat);

        var badRequest = Assert.IsType<BadRequest<string>>(eredmeny);
        Assert.Equal("A teve púpja csak 1 vagy 2 lehet!", badRequest.Value);
    }

    [Fact]
    public async Task Delete_Sikeres_Torles()
    {
        var db = GetInMemoryDb();
        var torlendo = new Camel { Name = "Törlendő Ödön", HumpCount = 1, LastFed = DateTime.Now };
        db.Camels.Add(torlendo);
        await db.SaveChangesAsync();

        var eredmeny = await Functions.Delete(db, torlendo.Id);

        Assert.IsType<Ok>(eredmeny);
        
        Assert.Equal(0, await db.Camels.CountAsync());
    }
    [Fact]
    public async Task Delete_Sikertelen_Torles()
    {
        var db = GetInMemoryDb();
        var torlendo = new Camel { Name = "Törlendő Ödön", HumpCount = 1, LastFed = DateTime.Now };
        db.Camels.Add(torlendo);
        await db.SaveChangesAsync();

        var eredmeny = await Functions.Delete(db, 2);

         Assert.IsType<NotFound>(eredmeny);
    }
}