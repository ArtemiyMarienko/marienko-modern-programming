using FitnessTraining.App.Data;
using FitnessTraining.App.Reports;
using FitnessTraining.Domain;
using Microsoft.Extensions.Configuration;

namespace FitnessTraining.App.Demos;

public static class Lab07Demo
{
    public static async Task RunAsync()
    {
        Console.WriteLine("\n=== ЛР7: JSON, файли, конфігурація ===");
        var config = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
            .Build();

        var relativePath = config["Storage:FilePath"]
            ?? throw new InvalidOperationException("Storage:FilePath is not configured.");
        var path = Path.Combine(AppContext.BaseDirectory, relativePath);
        var indented = bool.TryParse(config["Storage:WriteIndented"], out var value) && value;

        var reports = SeedData.Create().GetAll()
            .Select(w => new WorkoutReport(
                w.Id, w.Athlete.Name, w.Status.ToString(), w.Exercises.Count, w.TotalVolume))
            .ToList();

        var store = new ReportFileStore(path, indented);
        await store.SaveAsync(reports);
        Console.WriteLine($"Збережено: {path}");

        var restored = await store.LoadAsync();
        foreach (var report in restored.Take(5))
            Console.WriteLine($"{report.AthleteName} | {report.Status} | {report.TotalVolume} кг");

        var completed = restored.Where(r => r.Status == nameof(WorkoutStatus.Completed)).ToList();
        Console.WriteLine($"Завершених: {completed.Count}, обсяг: {completed.Sum(r => r.TotalVolume)} кг");

        Console.WriteLine("Перевірка помилок:");
        var missing = Path.Combine(AppContext.BaseDirectory, "data", "missing.json");
        await new ReportFileStore(missing, indented).LoadAsync();
        var broken = Path.Combine(AppContext.BaseDirectory, "data", "broken.json");
        await File.WriteAllTextAsync(broken, "{ broken");
        await new ReportFileStore(broken, indented).LoadAsync();
    }
}
