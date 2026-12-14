using FitnessTraining.Domain;
using FitnessTraining.Domain.Repositories;

namespace FitnessTraining.App.Data;

public static class SeedData
{
    public static InMemoryRepository<Workout> Create()
    {
        string[] names = ["Олег Бондар", "Ірина Коваль", "Максим Шевченко", "Анна Мельник", "Дмитро Ткач"];
        var athletes = names
            .Select((name, i) => new Athlete { Name = name, Email = $"athlete{i + 1}@example.com" })
            .ToArray();

        (string Name, decimal Weight)[] exercises =
        [
            ("Жим лежачи", 60), ("Присідання", 90), ("Станова тяга", 110),
            ("Тяга блока", 45), ("Випади", 30), ("Жим ногами", 140)
        ];

        var repository = new InMemoryRepository<Workout>();
        for (var i = 0; i < 18; i++)
        {
            var workout = new Workout(athletes[i % athletes.Length], $"Тренування №{i + 1}");
            for (var e = 0; e <= i % 3; e++)
            {
                var (name, weight) = exercises[(i + e) % exercises.Length];
                var exercise = workout.AddExercise(name);
                for (var s = 0; s < 3 + i % 4; s++)
                    exercise.AddSet(6 + (i + s) % 7, weight + i % 5 * 5);
            }

            if (i % 6 == 5)
            {
                workout.Cancel();
            }
            else if (i % 6 != 4)
            {
                workout.Start();
                if (i % 6 != 3)
                    workout.Complete();
            }

            repository.Add(workout);
        }

        return repository;
    }
}
