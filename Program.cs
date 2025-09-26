// Program.cs
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ScientificRagApp;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices(services =>
{
    // PostgreSQL с pgvector
    services.AddDbContext<RagDbContext>(options =>
        options.UseNpgsql("Host=localhost;Port=6666;Database=scientific_rag;Username=admin;Password=admin;Include Error Detail=true",
            o => o.UseVector()));

    // Регистрируем сервисы
    services.AddSingleton<IOllamaService, OllamaService>();
    services.AddScoped<IDocumentService, DocumentService>();
    services.AddScoped<IEmbeddingService, EmbeddingService>();
    services.AddScoped<IRagService, RagService>();
    services.AddScoped<RagApplication>();
});

var app = builder.Build();

// Создаем базу данных
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RagDbContext>();
    await context.Database.EnsureCreatedAsync();
}

// Запускаем приложение
var ragApp = app.Services.GetRequiredService<RagApplication>();
await ragApp.RunAsync(args);