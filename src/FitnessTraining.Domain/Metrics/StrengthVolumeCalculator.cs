namespace FitnessTraining.Domain.Metrics;

public sealed class StrengthVolumeCalculator : IWorkoutMetricCalculator
{
    public string Name => "Силовий обсяг, кг";

    public decimal Calculate(Workout workout)
    {
        ArgumentNullException.ThrowIfNull(workout);
        return workout.TotalVolume;
    }
}
