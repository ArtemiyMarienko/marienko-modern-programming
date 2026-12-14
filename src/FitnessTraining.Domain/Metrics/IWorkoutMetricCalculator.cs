namespace FitnessTraining.Domain.Metrics;

public interface IWorkoutMetricCalculator
{
    string Name { get; }
    decimal Calculate(Workout workout);
}
