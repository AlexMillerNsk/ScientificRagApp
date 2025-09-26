using System.Text;
using OllamaSharp;


namespace ScientificRagApp;

public interface IOllamaService
{
    Task<float[]> GenerateEmbeddingAsync(string text);
    Task<string> GenerateResponseAsync(string prompt);
}

public class OllamaService : IOllamaService
{
    private readonly OllamaApiClient _ollamaClient;
    private const string EmbeddingModel = "mxbai-embed-large";
    private const string ChatModel = "llama3.1:8b";

    public OllamaService()
    {
        _ollamaClient = new OllamaApiClient(new Uri("http://localhost:11434"));
        // Устанавливаем модель по умолчанию
        _ollamaClient.SelectedModel = ChatModel;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        try
        {
            var embedResponse = await _ollamaClient.EmbedAsync(text);
        
            // Берем первый (и единственный) эмбеддинг из списка
            return embedResponse.Embeddings.FirstOrDefault() ?? new float[0];
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при создании эмбеддинга: {ex.Message}");
            throw;
        }
    }

    public async Task<string> GenerateResponseAsync(string prompt)
    {
        // ИСПРАВЛЕННЫЙ КОД: используем GenerateAsync вместо Generate
        var responseBuilder = new StringBuilder();
        
        await foreach (var stream in _ollamaClient.GenerateAsync(prompt))
        {
            responseBuilder.Append(stream.Response);
        }
        
        return responseBuilder.ToString();
    }
}