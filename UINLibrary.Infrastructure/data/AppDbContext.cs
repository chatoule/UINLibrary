using Microsoft.EntityFrameworkCore;
using UINLibrary.Domain.Entities;

namespace UINLibrary.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Titre).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Auteur).IsRequired().HasMaxLength(200);
            entity.Property(b => b.ISBN).HasMaxLength(20);
            entity.Property(b => b.Categorie)
                  .HasConversion<string>();
        });
    }
}
