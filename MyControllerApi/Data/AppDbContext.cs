using MyControllerApi.Models;
using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace MyControllerApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }



    public DbSet<DocumentChunk> DocumentChunks  { get; set; }
    public DbSet<Document> Documents { get; set; } 




    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //https://github.com/pgvector/pgvector-dotnet
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.Property(e => e.Embedding)
                  .HasColumnType("vector(1536)");
        });

        modelBuilder.Entity<Document>()
            .HasMany(d => d.Chunks)
            .WithOne()
            .HasForeignKey(c => c.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        
    }
}