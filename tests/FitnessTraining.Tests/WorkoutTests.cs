using FitnessTraining.Domain;

namespace FitnessTraining.Tests;

public class WorkoutTests
{
    private static Workout CreateWorkout() =>
        new(new Athlete { Name = "Test", Email = "test@example.com" }, "Test workout");

    [Fact]
    public void TotalVolume_WithTwoSets_ReturnsSum()
    {
        var workout = CreateWorkout();
        var exercise = workout.AddExercise("Squat");

        exercise.AddSet(10, 50);
        exercise.AddSet(5, 80);

        Assert.Equal(900m, workout.TotalVolume);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddSet_WithInvalidRepetitions_ThrowsAndKeepsSets(int repetitions)
    {
        var exercise = CreateWorkout().AddExercise("Squat");

        Assert.Throws<ArgumentOutOfRangeException>(() => exercise.AddSet(repetitions, 50));

        Assert.Empty(exercise.Sets);
    }

    [Fact]
    public void Complete_WorkoutInProgress_ChangesStatus()
    {
        var workout = CreateWorkout();
        workout.AddExercise("Squat").AddSet(10, 50);
        workout.Start();

        workout.Complete();

        Assert.Equal(WorkoutStatus.Completed, workout.Status);
    }

    [Fact]
    public void AddSet_ToCompletedWorkout_ThrowsAndKeepsSets()
    {
        var workout = CreateWorkout();
        var exercise = workout.AddExercise("Squat");
        exercise.AddSet(10, 50);
        workout.Start();
        workout.Complete();

        Assert.Throws<InvalidOperationException>(() => exercise.AddSet(5, 60));

        Assert.Single(exercise.Sets);
    }

    [Fact]
    public void WorkoutCompleted_IsRaisedOnlyAfterSuccess()
    {
        var workout = CreateWorkout();
        workout.AddExercise("Squat").AddSet(10, 50);
        var first = 0;
        var second = 0;
        workout.WorkoutCompleted += (_, _) => first++;
        workout.WorkoutCompleted += (_, _) => second++;

        Assert.Throws<InvalidOperationException>(workout.Complete);
        Assert.Equal(0, first);

        workout.Start();
        workout.Complete();

        Assert.Equal(1, first);
        Assert.Equal(1, second);
    }
}
