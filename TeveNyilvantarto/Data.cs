using Microsoft.EntityFrameworkCore;

namespace TeveNyilvantarto
{
    public class Camel{
        public int Id {get; set;}
        public required string Name{get; set;}
        public string? Color {get;set;}
        public int HumpCount {get;set;}
        public DateTime LastFed {get;set;}
    }

    public class CamelDbContext : DbContext
    {
        public CamelDbContext(DbContextOptions<CamelDbContext> options)
            : base(options)
        {
        }
        public DbSet<Camel> Camels => Set<Camel>();
    }
}