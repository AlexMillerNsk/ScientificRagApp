using Microsoft.EntityFrameworkCore;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace ScientificRagApp;

public interface IEmbeddingService
{
    Task ProcessDocumentAsync(string filePath, string title);
    Task<List<DocumentChunk>> SearchSimilarChunksAsync(string query, int limit = 5);
}

public class EmbeddingService : IEmbeddingService
{
    private readonly RagDbContext _context;
    private readonly IOllamaService _ollamaService;
    private readonly IDocumentService _documentService;

    public EmbeddingService(RagDbContext context, IOllamaService ollamaService, IDocumentService documentService)
    {
        _context = context;
        _ollamaService = ollamaService;
        _documentService = documentService;
    }

    public async Task ProcessDocumentAsync(string filePath, string title)
    {
        Console.WriteLine($"Обработка документа: {title}");

        // Создаем запись документа
        var document = new Document
        {
            Title = title,
            FilePath = filePath
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        // Загружаем и разбиваем на чанки
        var chunks = await _documentService.LoadAndChunkDocumentAsync(filePath);
        Console.WriteLine($"Создано {chunks.Count} чанков");

        // Создаем эмбеддинги для каждого чанка
        for (int i = 0; i < chunks.Count; i++)
        {
            Console.WriteLine($"Обработка чанка {i + 1}/{chunks.Count}");
            
            var embedding = await _ollamaService.GenerateEmbeddingAsync(chunks[i]);
            var vector = new Vector(embedding);

            var chunk = new DocumentChunk
            {
                DocumentId = document.Id,
                Content = chunks[i],
                Embedding = vector,
                ChunkIndex = i
            };

            _context.DocumentChunks.Add(chunk);
        }

        await _context.SaveChangesAsync();
        Console.WriteLine("Документ успешно обработан и сохранен в базе данных");
    }

    public async Task<List<DocumentChunk>> SearchSimilarChunksAsync(string query, int limit = 5)
    {
        var queryEmbedding = await _ollamaService.GenerateEmbeddingAsync(query);
        var queryVector = new Vector(queryEmbedding);

        var similarChunks = await _context.DocumentChunks
            .Include(c => c.Document)
            .OrderBy(c => c.Embedding!.CosineDistance(queryVector))  // Добавлен ! после Embedding
            .Take(limit)
            .ToListAsync();

        return similarChunks;
    }
}