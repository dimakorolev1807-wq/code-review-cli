using OpenAI;
using OpenAI.Chat;
using System.ClientModel;

var apiKey = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");

if (string.IsNullOrEmpty(apiKey))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Ошибка: переменная среды OPENROUTER_API_KEY не задана.");
    Console.ResetColor();
    return;
}

if (args.Length == 0)
{
    Console.WriteLine("Использование: CodeReviewCli <путь_к_файлу.cs>");
    return;
}

var filePath = args[0];

if (!File.Exists(filePath))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Ошибка: файл '{filePath}' не найден.");
    Console.ResetColor();
    return;
}

var code = await File.ReadAllTextAsync(filePath);
var fileName = Path.GetFileName(filePath);

Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"Анализируем файл: {fileName}");
Console.WriteLine("Отправляем запрос в AI...\n");
Console.ResetColor();

var prompt = "Ты — опытный C# разработчик. Сделай code review следующего файла.\n\n" +
             "Файл: " + fileName + "\n\n" +
             "```csharp\n" + code + "\n```\n\n" +
             "Структура ответа:\n" +
             "## Общая оценка\n(1-2 предложения)\n\n" +
             "## Проблемы и замечания\n(конкретные проблемы с указанием строк)\n\n" +
             "## Что сделано хорошо\n(положительные моменты)\n\n" +
             "## Рекомендации\n(конкретные улучшения)\n\n" +
             "Отвечай на русском языке.";

var client = new OpenAIClient(
    new ApiKeyCredential(apiKey),
    new OpenAIClientOptions { Endpoint = new Uri("https://openrouter.ai/api/v1") }
);

var chatClient = client.GetChatClient("nvidia/nemotron-3-super-120b-a12b:free");
var response = await chatClient.CompleteChatAsync(
    new UserChatMessage(prompt)
);

var review = response.Value.Content.Count > 0
    ? response.Value.Content[0].Text
    : response.Value.Refusal ?? "Модель не вернула ответ.";

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("=== CODE REVIEW ===\n");
Console.ResetColor();
Console.WriteLine(review);

var outputPath = Path.ChangeExtension(filePath, ".review.md");
var markdown = "# Code Review: " + fileName + "\n\n" +
               "> Сгенерировано с помощью Mistral AI (OpenRouter)\n" +
               "> Дата: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "\n\n" +
               review;

await File.WriteAllTextAsync(outputPath, markdown);

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("\n✅ Review сохранён в файл: " + outputPath);
Console.ResetColor();