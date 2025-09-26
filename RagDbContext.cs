using Microsoft.EntityFrameworkCore;
using Pgvector;

namespace ScientificRagApp;

public class RagDbContext : DbContext
{
    public RagDbContext(DbContextOptions<RagDbContext> options) : base(options) { }

    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentChunk> DocumentChunks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настройка pgvector
        modelBuilder.HasPostgresExtension("vector");

        modelBuilder.Entity<Document>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
        });

        modelBuilder.Entity<DocumentChunk>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.Embedding).HasColumnType("vector(1024)"); // Размер вектора для mxbai-embed-large
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("NOW()");
            
            entity.HasOne(e => e.Document)
                .WithMany(d => d.Chunks)
                .HasForeignKey(e => e.DocumentId);

            // Индекс для быстрого векторного поиска
            entity.HasIndex(e => e.Embedding).HasMethod("hnsw")
                .HasOperators("vector_cosine_ops");
        });
    }
}

// Модели
public class Document
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string FilePath { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<DocumentChunk> Chunks { get; set; } = new();
}

public class DocumentChunk
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public Document Document { get; set; }
    public string Content { get; set; }
    public Vector Embedding { get; set; }
    public int ChunkIndex { get; set; }
    public DateTime CreatedAt { get; set; }
}