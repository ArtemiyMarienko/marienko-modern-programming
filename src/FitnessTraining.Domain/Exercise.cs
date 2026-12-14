namespace FitnessTraining.Domain;

public sealed class Exercise
{
    private readonly List<ExerciseSet> _sets = [];
    private bool _isLocked;

    internal Exercise(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
    }

    public string Name { get; }
    public ExerciseTarget? Target { get; private set; }
    public IReadOnlyCollection<ExerciseSet> Sets => _sets.AsReadOnly();
    public decimal TotalVolume => _sets.Sum(set => set.Volume);
    public int TotalRepetitions => _sets.Sum(set => set.Repetitions);
    public decimal MaxWeight => _sets.Count == 0 ? 0 : _sets.Max(set => set.Weight);

    public ExerciseSet AddSet(int repetitions, decimal weight)
    {
        EnsureEditable();
        var set = new ExerciseSet(repetitions, weight);
        _sets.Add(set);
        return set;
    }

    public bool RemoveSet(ExerciseSet set)
    {
        ArgumentNullException.ThrowIfNull(set);
        EnsureEditable();
        return _sets.Remove(set);
    }

    public void SetTarget(int repetitions, decimal? weight)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(repetitions);
        if (weight is < 0)
            throw new ArgumentOutOfRangeException(nameof(weight), "Weight cannot be negative.");
        Target = new ExerciseTarget(Name, repetitions, weight);
    }

    internal void Lock() => _isLocked = true;

    private void EnsureEditable()
    {
        if (_isLocked)
            throw new InvalidOperationException("Sets cannot be changed in a finished workout.");
    }
}
