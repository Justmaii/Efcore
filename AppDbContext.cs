using Microsoft.EntityFrameworkCore;

public class AppDbContext:DbContext
{
    public DbSet<Kitap> Kitaplar {get;set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=.; Database=MyProjectDB; Trusted_Connection=True; TrustServerCertificate=True;");
        
    }
}