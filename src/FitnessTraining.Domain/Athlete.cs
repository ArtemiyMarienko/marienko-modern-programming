namespace FitnessTraining.Domain;

public sealed class Athlete
{
    public Athlete(string name, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);
        Name = name.Trim();
        Email = email.Trim();
    }

    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Email { get; }
}
