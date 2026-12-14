using FitnessTraining.Domain;

namespace FitnessTraining.App.Subscribers;

public sealed class ProgressService
{
    public decimal TotalVolume { get; private set; }

    public void Handle(object? sender, Workout workout)
    {
        TotalVolume += workout.TotalVolume;
        Console.WriteLine($"ProgressService: накопичений обсяг {TotalVolume} кг");
    }
}
