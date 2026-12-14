using FitnessTraining.App.Data;
using FitnessTraining.Domain;

namespace FitnessTraining.App.Demos;

public static class Lab04Demo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ЛР4: LINQ ===");
        var workouts = SeedData.Create().GetAll();

        var completed = workouts.Where(w => w.Status == WorkoutStatus.Completed).ToList();
        Console.WriteLine($"1. Завершених тренувань: {completed.Count}");

        Console.WriteLine("2. Топ-5 за обсягом:");
        foreach (var w in workouts.OrderByDescending(w => w.TotalVolume).Take(5))
            Console.WriteLine($"   {w.Title} ({w.Athlete.Name}): {w.TotalVolume} кг");

        Console.WriteLine($"3. Загальний обсяг: {workouts.Sum(w => w.TotalVolume)} кг");

        var averageSets = workouts.Average(w => w.Exercises.Sum(e => e.Sets.Count));
        Console.WriteLine($"4. Середня кількість підходів: {averageSets:F2}");

        Console.WriteLine("5. Тренування спортсменів:");
        foreach (var group in workouts.GroupBy(w => w.Athlete.Name))
            Console.WriteLine($"   {group.Key}: {group.Count()}");

        var exercises = workouts.SelectMany(w => w.Exercises).ToList();
        Console.WriteLine($"6. Усього вправ: {exercises.Count}");

        Console.WriteLine("7. Топ-3 вправи за повтореннями:");
        var top = exercises
            .GroupBy(e => e.Name)
            .Select(g => new { Name = g.Key, Repetitions = g.Sum(e => e.TotalRepetitions) })
            .OrderByDescending(x => x.Repetitions)
            .Take(3);
        foreach (var item in top)
            Console.WriteLine($"   {item.Name}: {item.Repetitions}");

        var heavy = exercises.Where(e => e.Sets.Any(s => s.Weight > 100)).Select(e => e.Name).Distinct();
        Console.WriteLine($"8. Вправи з вагою понад 100 кг: {string.Join(", ", heavy)}");

        Console.WriteLine($"9. Є тренування з обсягом понад 10000: {workouts.Any(w => w.TotalVolume > 10000)}");

        var maxWeights = exercises
            .GroupBy(e => e.Name)
            .ToDictionary(g => g.Key, g => g.Max(e => e.MaxWeight));
        Console.WriteLine("10. Максимальна вага:");
        foreach (var (name, weight) in maxWeights)
            Console.WriteLine($"   {name}: {weight} кг");
    }
}
