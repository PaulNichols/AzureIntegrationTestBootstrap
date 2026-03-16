using Bootstrap.Testing;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Bootstrap.Testing.Tests.Fixtures;

public sealed class CosmosEmulatorFixture : IAsyncLifetime
{
    private readonly IContainer cosmosContainer = new ContainerBuilder("mcr.microsoft.com/cosmosdb/linux/azure-cosmos-emulator:latest")
        .WithEnvironment("AZURE_COSMOS_EMULATOR_PARTITION_COUNT", "2")
        .WithPortBinding(8081, true)
        .WithPortBinding(10250, true)
        .WithPortBinding(10251, true)
        .WithPortBinding(10252, true)
        .WithPortBinding(10253, true)
        .WithPortBinding(10254, true)
        .WithPortBinding(10255, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(8081))
        .Build();

    public Uri Endpoint { get; private set; } = new("https://127.0.0.1:8081/");

    public async Task InitializeAsync()
    {
        await cosmosContainer.StartAsync().ConfigureAwait(false);
        Endpoint = EmulatorConnectionStrings.CreateCosmosEndpoint(cosmosContainer.GetMappedPublicPort(8081));
    }

    public Task DisposeAsync() => cosmosContainer.DisposeAsync().AsTask();
}
