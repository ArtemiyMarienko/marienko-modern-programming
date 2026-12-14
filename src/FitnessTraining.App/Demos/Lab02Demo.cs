using FitnessTraining.Domain;
using FitnessTraining.Domain.Metrics;

namespace FitnessTraining.App.Demos;

public static class Lab02Demo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ЛР2: ООП ===");
        var athlete = new Athlete { Name = "Олег Бондар", Email = "oleh@example.com" };
        var workout = new Workout(athlete, "Ноги");
        var squat = workout.AddExercise("Присідання");
        squat.AddSet(10, 60);
        squat.AddSet(8, 80);
        var extra = squat.AddSet(5, 90);
        squat.RemoveSet(extra);

        workout.Start();
        workout.Complete();

        IWorkoutMetricCalculator[] calculators =
            [new StrengthVolumeCalculator(), new RepetitionCalculator()];

        foreach (var calculator in calculators)
            Console.WriteLine($"{calculator.Name}: {calculator.Calculate(workout)}");

        Console.WriteLine($"Статус: {workout.Status}");
    }
}
