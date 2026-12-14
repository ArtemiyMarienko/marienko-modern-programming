using FitnessTraining.Domain;

namespace FitnessTraining.App.Subscribers;

public sealed class LoggingService(Action<string> logger)
{
    public void Handle(object? sender, Workout workout) =>
        logger($"LoggingService: тренування «{workout.Title}» завершено");
}
