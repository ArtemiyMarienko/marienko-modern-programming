using FitnessTraining.App.Subscribers;
using FitnessTraining.Domain;
using FitnessTraining.Domain.Extensions;

namespace FitnessTraining.App.Demos;

public static class Lab05Demo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ЛР5: делегати, події, розширення ===");
        Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        Func<Workout, double> score = w => (double)w.TotalVolume / 100;
        Predicate<Workout> isHighVolume = w => w.TotalVolume >= 5000;

        var athlete = new Athlete { Name = "Максим Шевченко", Email = "max@example.com" };
        var workout = new Workout(athlete, "Жим ногами");
        var progress = new ProgressService();
        var logging = new LoggingService(logger);
        workout.WorkoutCompleted += progress.Handle;
        workout.WorkoutCompleted += logging.Handle;

        var legPress = workout.AddExercise("Жим ногами");
        for (var i = 0; i < 4; i++)
            legPress.AddSet(10, 140);
        logger("Вправу додано");
        workout.Start();
        logger("Тренування розпочато");
        workout.Complete();
        logger("Операцію завершення виконано");

        workout.WorkoutCompleted -= progress.Handle;
        workout.WorkoutCompleted -= logging.Handle;

        Console.WriteLine($"Оцінка: {score(workout)}");
        Console.WriteLine($"Високий обсяг (Predicate): {isHighVolume(workout)}");
        Console.WriteLine($"IsHighVolume(): {workout.IsHighVolume()}");
        Console.WriteLine($"Важка вправа (extension block): {legPress.IsHeavy}");
        Console.WriteLine(workout.GetSummary());
    }
}
