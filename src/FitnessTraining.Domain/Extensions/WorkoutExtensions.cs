namespace FitnessTraining.Domain.Extensions;

public static class WorkoutExtensions
{
    public static bool IsHighVolume(this Workout workout) => workout.TotalVolume >= 5000;

    public static string GetSummary(this Workout workout) =>
        $"{workout.Title}: {workout.Athlete.Name}, {workout.Status}, {workout.TotalVolume} кг";

    extension(Exercise exercise)
    {
        public bool IsHeavy => exercise.MaxWeight > 100;
    }
}
