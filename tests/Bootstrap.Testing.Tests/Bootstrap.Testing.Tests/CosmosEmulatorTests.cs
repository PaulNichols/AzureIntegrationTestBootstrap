using Bootstrap.Testing;
using Bootstrap.Testing.Tests.Fixtures;
using Bootstrap.Testing.Tests.Infrastructure;
using FluentAssertions;
using Microsoft.Azure.Cosmos;

namespace Bootstrap.Testing.Tests;

public sealed class CosmosEmulatorTests
{
    [SkippableFact]
    [Trait("Category", "Docker")]
    public async Task CosmosRoundTrip_WorksAgainstCosmosEmulator()
    {
        DockerTestGate.SkipIfDisabled();

        var fixture = new CosmosEmulatorFixture();
        await fixture.InitializeAsync().ConfigureAwait(false);

        try
        {
            using var cosmosClient = new CosmosClient(
                fixture.Endpoint.ToString(),
                EmulatorConnectionStrings.CosmosEmulatorKey,
                new CosmosClientOptions
                {
                    ConnectionMode = ConnectionMode.Gateway,
                    HttpClientFactory = () =>
                    {
                        var handler = new HttpClientHandler
                        {
                            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                        };

                        return new HttpClient(handler);
                    }
                });

            var databaseId = $"bootstrap-{Guid.NewGuid():N}";
            var database = await cosmosClient.CreateDatabaseAsync(databaseId).ConfigureAwait(false);

            try
            {
                var container = await database.Database.CreateContainerIfNotExistsAsync("orders", "/id").ConfigureAwait(false);
                var payload = new { id = Guid.NewGuid().ToString("N"), status = "accepted" };

                await container.Container.UpsertItemAsync(payload, new PartitionKey(payload.id)).ConfigureAwait(false);
                var response = await container.Container.ReadItemAsync<dynamic>(payload.id, new PartitionKey(payload.id)).ConfigureAwait(false);

                ((string)response.Resource.id).Should().Be(payload.id);
            }
            finally
            {
                await database.Database.DeleteAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            await fixture.DisposeAsync().ConfigureAwait(false);
        }
    }
}
