using Bootstrap.Testing;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace Bootstrap.Testing.Tests.Fixtures;

public sealed class AzuriteFixture : IAsyncLifetime
{
    private readonly IContainer azuriteContainer = new ContainerBuilder("mcr.microsoft.com/azure-storage/azurite:latest")
        .WithCommand("azurite", "--blobHost", "0.0.0.0", "--queueHost", "0.0.0.0", "--tableHost", "0.0.0.0", "--skipApiVersionCheck")
        .WithPortBinding(10000, true)
        .WithPortBinding(10001, true)
        .WithPortBinding(10002, true)
        .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(10000))
        .Build();

    public string BlobConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        await azuriteContainer.StartAsync().ConfigureAwait(false);
        var blobPort = azuriteContainer.GetMappedPublicPort(10000);
        BlobConnectionString = EmulatorConnectionStrings.CreateAzuriteBlobConnectionString(blobPort);
    }

    public Task DisposeAsync() => azuriteContainer.DisposeAsync().AsTask();
}
