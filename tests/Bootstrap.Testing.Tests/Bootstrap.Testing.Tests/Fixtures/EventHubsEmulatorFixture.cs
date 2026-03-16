using Bootstrap.Testing;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;

namespace Bootstrap.Testing.Tests.Fixtures;

public sealed class EventHubsEmulatorFixture : IAsyncLifetime
{
    private readonly string configDirectory = Path.Combine(Path.GetTempPath(), $"{nameof(EventHubsEmulatorFixture)}-{Guid.NewGuid():N}");
    private readonly INetwork network = new NetworkBuilder().Build();
    private readonly IContainer azuriteContainer;
    private readonly IContainer emulatorContainer;

    public EventHubsEmulatorFixture()
    {
        Directory.CreateDirectory(configDirectory);
        var configPath = Path.Combine(configDirectory, "Config.json");

        File.WriteAllText(configPath, """
            {
              "UserConfig": {
                "NamespaceConfig": [
                  {
                    "Type": "EventHub",
                    "Name": "emulatorNs1",
                    "Entities": [
                      {
                        "Name": "orders-stream",
                        "PartitionCount": "2"
                      }
                    ]
                  }
                ],
                "LoggingConfig": {
                  "Type": "Console"
                }
              }
            }
            """);

        azuriteContainer = new ContainerBuilder("mcr.microsoft.com/azure-storage/azurite:latest")
            .WithCommand("azurite", "--blobHost", "0.0.0.0", "--queueHost", "0.0.0.0", "--tableHost", "0.0.0.0", "--skipApiVersionCheck")
            .WithNetwork(network)
            .WithNetworkAliases("azurite")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(10000))
            .Build();

        emulatorContainer = new ContainerBuilder("mcr.microsoft.com/azure-messaging/eventhubs-emulator:latest")
            .WithEnvironment("ACCEPT_EULA", "Y")
            .WithEnvironment("BLOB_SERVER", "azurite")
            .WithEnvironment("METADATA_SERVER", "azurite")
            .WithPortBinding(5672, true)
            .WithPortBinding(5300, true)
            .WithPortBinding(9092, true)
            .WithNetwork(network)
            .WithResourceMapping(new FileInfo(configPath), "/Eventhubs_Emulator/ConfigFiles")
            .DependsOn(azuriteContainer)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(5672).UntilInternalTcpPortIsAvailable(5300))
            .Build();
    }

    public string ConnectionString { get; private set; } = string.Empty;
    public int AmqpPort { get; private set; }

    public async Task InitializeAsync()
    {
        await network.CreateAsync().ConfigureAwait(false);
        await azuriteContainer.StartAsync().ConfigureAwait(false);
        await emulatorContainer.StartAsync().ConfigureAwait(false);

        AmqpPort = emulatorContainer.GetMappedPublicPort(5672);
        ConnectionString = EmulatorConnectionStrings.CreateEventHubsConnectionString(
            "127.0.0.1",
            AmqpPort);
    }

    public async Task DisposeAsync()
    {
        await emulatorContainer.DisposeAsync().ConfigureAwait(false);
        await azuriteContainer.DisposeAsync().ConfigureAwait(false);
        await network.DeleteAsync().ConfigureAwait(false);

        if (Directory.Exists(configDirectory))
        {
            Directory.Delete(configDirectory, true);
        }
    }
}
