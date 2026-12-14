using System.Text.Json;

namespace FitnessTraining.App.Reports;

public sealed class ReportFileStore(string filePath, bool writeIndented)
{
    public async Task SaveAsync(IEnumerable<WorkoutReport> reports)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
        var options = new JsonSerializerOptions { WriteIndented = writeIndented };
        await File.WriteAllTextAsync(filePath, JsonSerializer.Serialize(reports, options));
    }

    public async Task<List<WorkoutReport>> LoadAsync()
    {
        try
        {
            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<List<WorkoutReport>>(json) ?? [];
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            Console.WriteLine($"Файл не знайдено: {filePath}");
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Некоректний JSON: {ex.Message}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"Помилка доступу до файлу: {ex.Message}");
        }

        return [];
    }
}
