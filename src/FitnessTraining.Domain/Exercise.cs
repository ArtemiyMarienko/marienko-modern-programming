namespace FitnessTraining.Domain;

public sealed class Exercise
{
    private readonly List<ExerciseSet> _sets = [];

    internal Exercise(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public string Name { get; }
    public IReadOnlyCollection<ExerciseSet> Sets => _sets.AsReadOnly();
    public decimal TotalVolume => _sets.Sum(set => set.Volume);
    public int TotalRepetitions => _sets.Sum(set => set.Repetitions);
    public decimal MaxWeight => _sets.Count == 0 ? 0 : _sets.Max(set => set.Weight);

    public ExerciseSet AddSet(int repetitions, decimal weight)
    {
        var set = new ExerciseSet(repetitions, weight);
        _sets.Add(set);
        return set;
    }

    public bool RemoveSet(ExerciseSet set)
    {
        return _sets.Remove(set);
    }
}
