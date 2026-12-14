namespace FitnessTraining.Domain;

public sealed class Workout
{
    private readonly List<Exercise> _exercises = [];

    public Workout(Athlete athlete, string title)
    {
        ArgumentNullException.ThrowIfNull(athlete);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        Athlete = athlete;
        Title = title.Trim();
    }

    public Guid Id { get; } = Guid.NewGuid();
    public Athlete Athlete { get; }
    public string Title { get; }
    public WorkoutStatus Status { get; private set; } = WorkoutStatus.Planned;
    public IReadOnlyCollection<Exercise> Exercises => _exercises.AsReadOnly();
    public decimal TotalVolume => _exercises.Sum(exercise => exercise.TotalVolume);

    public event EventHandler<Workout>? WorkoutCompleted;

    public Exercise AddExercise(string name)
    {
        if (Status is WorkoutStatus.Completed or WorkoutStatus.Cancelled)
            throw new InvalidOperationException("Exercises cannot be added to a finished workout.");

        var exercise = new Exercise(name);
        _exercises.Add(exercise);
        return exercise;
    }

    public void Start()
    {
        if (Status != WorkoutStatus.Planned)
            throw new InvalidOperationException($"Workout with status {Status} cannot be started.");
        Status = WorkoutStatus.InProgress;
    }

    public void Complete()
    {
        if (Status != WorkoutStatus.InProgress)
            throw new InvalidOperationException("Only a workout in progress can be completed.");
        if (!_exercises.Any(exercise => exercise.Sets.Count > 0))
            throw new DomainRuleViolationException("A workout without any set cannot be completed.");
        Status = WorkoutStatus.Completed;
        _exercises.ForEach(exercise => exercise.Lock());
        WorkoutCompleted?.Invoke(this, this);
    }

    public void Cancel()
    {
        if (Status is WorkoutStatus.Completed or WorkoutStatus.Cancelled)
            throw new InvalidOperationException($"Workout with status {Status} cannot be cancelled.");
        Status = WorkoutStatus.Cancelled;
        _exercises.ForEach(exercise => exercise.Lock());
    }
}
