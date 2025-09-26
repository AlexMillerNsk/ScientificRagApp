namespace ScientificRagApp;

public class RagApplication
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IRagService _ragService;

    public RagApplication(IEmbeddingService embeddingService, IRagService ragService)
    {
        _embeddingService = embeddingService;
        _ragService = ragService;
    }

    public async Task RunAsync(string[] args)
    {
        Console.WriteLine("=== RAG система для научных отчетов ===");
        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Загрузить документ");
            Console.WriteLine("2. Задать вопрос");
            Console.WriteLine("3. Выход");
            Console.Write("Ваш выбор: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await LoadDocumentAsync();
                        break;
                    case "2":
                        await AskQuestionAsync();
                        break;
                    case "3":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine();
        }
    }

    private async Task LoadDocumentAsync()
    {
        Console.Write("Введите путь к файлу: ");
        var filePath = Console.ReadLine();

        Console.Write("Введите название документа: ");
        var title = Console.ReadLine();

        if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(title))
        {
            Console.WriteLine("Путь к файлу и название не могут быть пустыми.");
            return;
        }

        await _embeddingService.ProcessDocumentAsync(filePath, title);
    }

    private async Task AskQuestionAsync()
    {
        Console.Write("Введите ваш вопрос: ");
        var question = Console.ReadLine();

        if (string.IsNullOrEmpty(question))
        {
            Console.WriteLine("Вопрос не может быть пустым.");
            return;
        }

        Console.WriteLine("Поиск ответа...");
        var answer = await _ragService.AskQuestionAsync(question);
        
        Console.WriteLine("Ответ:");
        Console.WriteLine(answer);
    }
}