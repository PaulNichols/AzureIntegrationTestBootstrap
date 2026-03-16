using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace Bootstrap.Testing;

public sealed class SimpleKustoClient(HttpClient httpClient)
{
    public async Task<string> ShowClusterAsync(CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync(
                "v1/rest/mgmt",
                new { csl = ".show cluster" },
                cancellationToken)
            .ConfigureAwait(false);

        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<JsonObject>(cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        return payload?.ToJsonString() ?? string.Empty;
    }
}
