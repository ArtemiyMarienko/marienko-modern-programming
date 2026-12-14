using System.Net.Http.Json;

namespace FitnessTraining.App.Contacts;

public sealed record ExternalUser(int Id, string Name, string Email);

public sealed class ExternalContactsClient(HttpClient client)
{
    public Task<ExternalUser?> GetUserAsync(int id, CancellationToken token) =>
        client.GetFromJsonAsync<ExternalUser>($"users/{id}", token);
}
