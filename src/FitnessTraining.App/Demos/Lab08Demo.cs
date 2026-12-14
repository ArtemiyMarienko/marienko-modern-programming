using System.Diagnostics;
using System.Text.Json;
using FitnessTraining.App.Contacts;
using Microsoft.Extensions.Configuration;

namespace FitnessTraining.App.Demos;

public static class Lab08Demo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("\n=== ЛР8: async та HTTP ===");
        var config = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();
        var baseUrl = config["ExternalApi:BaseUrl"]
            ?? throw new InvalidOperationException("ExternalApi:BaseUrl is not configured.");

        await LoadAsync(baseUrl);
        Console.WriteLine("Перевірка помилки (неіснуюча адреса):");
        await LoadAsync("https://no-such-server.invalid/");
    }

    private static async Task LoadAsync(string baseUrl)
    {
        using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var contacts = new ExternalContactsClient(http);
        int[] ids = [1, 2, 3];

        try
        {
            Console.WriteLine("Loading external contacts...");
            var watch = Stopwatch.StartNew();
            var users = await Task.WhenAll(ids.Select(id => contacts.GetUserAsync(id, cts.Token)));
            var parallelTime = watch.ElapsedMilliseconds;

            Console.WriteLine($"Received: {users.Length}");
            Console.WriteLine("Потенційні учасники тренувань:");
            foreach (var user in users.OfType<ExternalUser>())
                Console.WriteLine($"{user.Id} | {user.Name} | {user.Email}");

            watch.Restart();
            foreach (var id in ids)
                await contacts.GetUserAsync(id, cts.Token);
            Console.WriteLine($"WhenAll: {parallelTime} мс, послідовно: {watch.ElapsedMilliseconds} мс");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Запит скасовано: перевищено час очікування.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Помилка мережі: {ex.Message}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Некоректна відповідь: {ex.Message}");
        }
    }
}
