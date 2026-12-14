namespace FitnessTraining.Domain;

public sealed class Athlete
{
    private readonly string _name = string.Empty;
    private readonly string _email = string.Empty;

    public Guid Id { get; } = Guid.NewGuid();

    public required string Name
    {
        get => _name;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _name = value.Trim();
        }
    }

    public required string Email
    {
        get => _email;
        init
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _email = value.Trim();
        }
    }

    public string? Notes { get; init; }
}
