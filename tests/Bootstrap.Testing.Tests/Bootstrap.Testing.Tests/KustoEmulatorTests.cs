using Bootstrap.Testing;
using Bootstrap.Testing.Tests.Fixtures;
using Bootstrap.Testing.Tests.Infrastructure;
using FluentAssertions;

namespace Bootstrap.Testing.Tests;

public sealed class KustoEmulatorTests
{
    [SkippableFact]
    [Trait("Category", "Docker")]
    public async Task ShowCluster_ReturnsClusterMetadata()
    {
        DockerTestGate.SkipIfDisabled();

        var fixture = new KustoEmulatorFixture();
        await fixture.InitializeAsync().ConfigureAwait(false);

        try
        {
            using var httpClient = new HttpClient
            {
                BaseAddress = fixture.ManagementEndpoint
            };

            var client = new SimpleKustoClient(httpClient);
            var payload = await client.ShowClusterAsync(CancellationToken.None).ConfigureAwait(false);

            payload.Should().Contain("Tables");
        }
        finally
        {
            await fixture.DisposeAsync().ConfigureAwait(false);
        }
    }
}
