using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Bootstrap.Testing.Tests.Fixtures;

public sealed class KustoEmulatorFixture : IAsyncLifetime
{
    private readonly IContainer kustoContainer = new ContainerBuilder("mcr.microsoft.com/azuredataexplorer/kustainer-linux:latest")
        .WithEnvironment("ACCEPT_EULA", "Y")
        .WithPortBinding(8080, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(8080))
        .Build();

    public Uri ManagementEndpoint { get; private set; } = new("http://127.0.0.1:8080/");

    public async Task InitializeAsync()
    {
        await kustoContainer.StartAsync().ConfigureAwait(false);
        ManagementEndpoint = new Uri($"http://127.0.0.1:{kustoContainer.GetMappedPublicPort(8080)}/");
    }

    public Task DisposeAsync() => kustoContainer.DisposeAsync().AsTask();
}
