namespace FitnessTraining.Domain;

public static class WorkoutDescriptions
{
    public static string GetWorkoutStatusDescription(WorkoutStatus status) => status switch
    {
        WorkoutStatus.Planned => "Заплановане",
        WorkoutStatus.InProgress => "Триває",
        WorkoutStatus.Completed => "Завершене",
        WorkoutStatus.Cancelled => "Скасоване",
        _ => "Невідомий статус"
    };

    public static string GetVolumeCategory(decimal totalVolume) => totalVolume switch
    {
        < 1000 => "Light",
        < 5000 => "Medium",
        _ => "High"
    };

    public static string GetWorkoutLabel(Workout workout) => workout switch
    {
        { Status: WorkoutStatus.Completed, TotalVolume: >= 5000 } => "HighVolumeWorkout",
        _ => "RegularWorkout"
    };
}
