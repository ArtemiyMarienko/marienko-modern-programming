namespace FitnessTraining.App.Reports;

public sealed record WorkoutReport(
    Guid WorkoutId,
    string AthleteName,
    string Status,
    int ExercisesCount,
    decimal TotalVolume);
