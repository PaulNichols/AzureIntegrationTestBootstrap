using Bootstrap.Testing;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Networks;

namespace Bootstrap.Testing.Tests.Fixtures;

public sealed class ServiceBusEmulatorFixture : IAsyncLifetime
{
    private const string SqlPassword = "BootstrapPassw0rd!";
    private readonly string configDirectory = Path.Combine(Path.GetTempPath(), $"{nameof(ServiceBusEmulatorFixture)}-{Guid.NewGuid():N}");
    private readonly INetwork network = new NetworkBuilder().Build();
    private readonly IContainer sqlContainer;
    private readonly IContainer emulatorContainer;

    public ServiceBusEmulatorFixture()
    {
        Directory.CreateDirectory(configDirectory);
        var configPath = Path.Combine(configDirectory, "Config.json");

        File.WriteAllText(configPath, """
            {
              "UserConfig": {
                "Namespaces": [
                  {
                    "Name": "sbemulatorns",
                    "Queues": [
                      {
                        "Name": "orders"
                      }
                    ]
                  }
                ]
              }
            }
            """);

        sqlContainer = new ContainerBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .WithEnvironment("ACCEPT_EULA", "Y")
            .WithEnvironment("MSSQL_SA_PASSWORD", SqlPassword)
            .WithNetwork(network)
            .WithNetworkAliases("mssql")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(1433))
            .Build();

        emulatorContainer = new ContainerBuilder("mcr.microsoft.com/azure-messaging/servicebus-emulator:latest")
            .WithEnvironment("ACCEPT_EULA", "Y")
            .WithEnvironment("SQL_SERVER", "mssql")
            .WithEnvironment("MSSQL_SA_PASSWORD", SqlPassword)
            .WithEnvironment("EMULATOR_HTTP_PORT", "5300")
            .WithPortBinding(5672, true)
            .WithPortBinding(5300, true)
            .WithNetwork(network)
            .WithResourceMapping(new FileInfo(configPath), "/ServiceBus_Emulator/ConfigFiles")
            .DependsOn(sqlContainer)
            .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(5672).UntilInternalTcpPortIsAvailable(5300))
            .Build();
    }

    public string ConnectionString { get; private set; } = string.Empty;
    public int AmqpPort { get; private set; }

    public async Task InitializeAsync()
    {
        await network.CreateAsync().ConfigureAwait(false);
        await sqlContainer.StartAsync().ConfigureAwait(false);
        await emulatorContainer.StartAsync().ConfigureAwait(false);

        AmqpPort = emulatorContainer.GetMappedPublicPort(5672);
        ConnectionString = EmulatorConnectionStrings.CreateServiceBusConnectionString(
            "127.0.0.1",
            AmqpPort);
    }

    public async Task DisposeAsync()
    {
        await emulatorContainer.DisposeAsync().ConfigureAwait(false);
        await sqlContainer.DisposeAsync().ConfigureAwait(false);
        await network.DeleteAsync().ConfigureAwait(false);

        if (Directory.Exists(configDirectory))
        {
            Directory.Delete(configDirectory, true);
        }
    }
}
