using FitnessTraining.Domain;

namespace FitnessTraining.App.Demos;

public static class Lab06Demo
{
    public static void Run()
    {
        Console.WriteLine("\n=== ЛР6: винятки та валідація ===");
        var athlete = new Athlete { Name = "Анна Мельник", Email = "anna@example.com" };
        var workout = new Workout(athlete, "Груди");
        var press = workout.AddExercise("Жим лежачи");
        var events = 0;
        workout.WorkoutCompleted += (_, _) => events++;

        Console.Write("Введіть кількість повторень: ");
        if (!int.TryParse(Console.ReadLine(), out var repetitions) || repetitions <= 0)
        {
            Console.WriteLine("Потрібне додатне ціле число. Використано значення 10.");
            repetitions = 10;
        }

        Try("AddExercise(empty name)", () => workout.AddExercise(" "));
        Try("AddSet(repetitions = -2)", () => press.AddSet(-2, 50));
        Try("AddSet(weight = -5)", () => press.AddSet(10, -5));
        workout.Start();
        Try("Complete() without sets", workout.Complete);
        Try($"AddSet({repetitions}, 50)", () => press.AddSet(repetitions, 50));
        Try("Complete()", workout.Complete);
        Try("Start() after completion", workout.Start);
        Try("AddSet() after completion", () => press.AddSet(8, 50));

        void Try(string operation, Action action)
        {
            Console.WriteLine($"Operation: {operation}");
            try
            {
                action();
                Console.WriteLine("Result: success");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Argument error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Operation error: {ex.Message}");
            }
            catch (DomainRuleViolationException ex)
            {
                Console.WriteLine($"Domain rule: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"Status: {workout.Status}, sets: {press.Sets.Count}, events: {events}");
            }
        }
    }
}
