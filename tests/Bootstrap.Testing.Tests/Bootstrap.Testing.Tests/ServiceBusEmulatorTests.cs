using Bootstrap.Testing.Tests.Fixtures;
using Bootstrap.Testing.Tests.Infrastructure;
using FluentAssertions;
using System.Net.Sockets;

namespace Bootstrap.Testing.Tests;

public sealed class ServiceBusEmulatorTests
{
    [SkippableFact]
    [Trait("Category", "Docker")]
    public async Task ServiceBusEmulator_ExposesAmqpEndpoint()
    {
        DockerTestGate.SkipIfDisabled();

        var fixture = new ServiceBusEmulatorFixture();
        await fixture.InitializeAsync().ConfigureAwait(false);

        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", fixture.AmqpPort).ConfigureAwait(false);

            client.Connected.Should().BeTrue();
            fixture.ConnectionString.Should().Contain("UseDevelopmentEmulator=true");
        }
        finally
        {
            await fixture.DisposeAsync().ConfigureAwait(false);
        }
    }
}
