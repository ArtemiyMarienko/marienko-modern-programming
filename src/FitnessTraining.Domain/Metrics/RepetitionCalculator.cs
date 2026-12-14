namespace FitnessTraining.Domain.Metrics;

public sealed class RepetitionCalculator : IWorkoutMetricCalculator
{
    public string Name => "Кількість повторень";

    public decimal Calculate(Workout workout)
    {
        ArgumentNullException.ThrowIfNull(workout);
        return workout.Exercises.Sum(exercise => exercise.TotalRepetitions);
    }
}
