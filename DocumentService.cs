using System.Text;

namespace ScientificRagApp;

public interface IDocumentService
{
    Task<List<string>> LoadAndChunkDocumentAsync(string filePath, int chunkSize = 1000);
}

public class DocumentService : IDocumentService
{
    public async Task<List<string>> LoadAndChunkDocumentAsync(string filePath, int chunkSize = 1000)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        var content = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
        return ChunkText(content, chunkSize);
    }

    private List<string> ChunkText(string text, int chunkSize)
    {
        var chunks = new List<string>();
        char[] delimiterChars = ['.', '!', '?', '\n', '\r'];
        var sentences = text.Split(delimiterChars, StringSplitOptions.RemoveEmptyEntries);
        
        var currentChunk = new StringBuilder();
        
        foreach (var sentence in sentences)
        {
            if (currentChunk.Length + sentence.Length > chunkSize && currentChunk.Length > 0)
            {
                chunks.Add(currentChunk.ToString().Trim());
                currentChunk.Clear();
            }
            
            currentChunk.AppendLine(sentence.Trim());
        }
        
        if (currentChunk.Length > 0)
        {
            chunks.Add(currentChunk.ToString().Trim());
        }
        
        return chunks.Where(c => !string.IsNullOrWhiteSpace(c)).ToList();
    }
}