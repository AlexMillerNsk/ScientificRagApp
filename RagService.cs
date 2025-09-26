using System.Text;

namespace ScientificRagApp;

public interface IRagService
{
    Task<string> AskQuestionAsync(string question);
}

public class RagService : IRagService
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IOllamaService _ollamaService;

    public RagService(IEmbeddingService embeddingService, IOllamaService ollamaService)
    {
        _embeddingService = embeddingService;
        _ollamaService = ollamaService;
    }

    public async Task<string> AskQuestionAsync(string question)
    {
        Console.WriteLine($"Поиск информации для вопроса: {question}");

        // Находим релевантные чанки
        var relevantChunks = await _embeddingService.SearchSimilarChunksAsync(question);
        
        if (!relevantChunks.Any())
        {
            return "К сожалению, в базе знаний не найдено релевантной информации для вашего вопроса.";
        }

        // Формируем контекст из найденных чанков
        var context = new StringBuilder();
        context.AppendLine("Контекст из научных документов:");
        context.AppendLine();

        foreach (var chunk in relevantChunks)
        {
            context.AppendLine($"Документ: {chunk.Document.Title}");
            context.AppendLine($"Содержание: {chunk.Content}");
            context.AppendLine("---");
        }

        // Создаем промпт для LLM
        var prompt = $@"
Ты - помощник для научных исследований. Используй предоставленный контекст для ответа на вопрос пользователя.

{context}

Вопрос пользователя: {question}

Ответ должен быть:
1. Основан исключительно на предоставленном контексте
2. Точным и научно обоснованным  
3. На русском языке
4. Если информации недостаточно, укажи это

Ответ:";

        // Получаем ответ от LLM
        var response = await _ollamaService.GenerateResponseAsync(prompt);
        return response;
    }
}