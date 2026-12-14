namespace FitnessTraining.Domain;

public sealed class ExerciseSet
{
    internal ExerciseSet(int repetitions, decimal weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(repetitions);
        ArgumentOutOfRangeException.ThrowIfNegative(weight);
        Repetitions = repetitions;
        Weight = weight;
    }

    public int Repetitions { get; }
    public decimal Weight { get; }
    public decimal Volume => Repetitions * Weight;
}
