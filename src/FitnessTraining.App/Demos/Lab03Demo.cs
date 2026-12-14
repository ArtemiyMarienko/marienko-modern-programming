using FitnessTraining.Domain;

namespace FitnessTraining.App.Demos;

public static class Lab03Demo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ЛР3: сучасне моделювання даних ===");
        var athlete = new Athlete
        {
            Name = "Ірина Коваль",
            Email = "iryna@example.com",
            Notes = "Тренується зранку"
        };
        var workout = new Workout(athlete, "Станова тяга");
        var deadlift = workout.AddExercise("Станова тяга");
        deadlift.SetTarget(5, 120);
        for (var i = 0; i < 5; i++)
            deadlift.AddSet(10, 110);
        workout.Start();
        workout.Complete();

        var first = new ExerciseTarget("Станова тяга", 5, 120);
        Console.WriteLine($"Ціль: {deadlift.Target}");
        Console.WriteLine($"Рівність record за значенням: {first == deadlift.Target}");
        Console.WriteLine($"Нотатки: {athlete.Notes ?? "немає"}");
        Console.WriteLine($"Статус: {WorkoutDescriptions.GetWorkoutStatusDescription(workout.Status)}");
        Console.WriteLine($"Категорія: {WorkoutDescriptions.GetVolumeCategory(workout.TotalVolume)}");
        Console.WriteLine($"Мітка: {WorkoutDescriptions.GetWorkoutLabel(workout)}");
    }
}
