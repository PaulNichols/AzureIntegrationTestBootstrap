using Bootstrap.Testing;
using FluentAssertions;

namespace Bootstrap.Testing.Tests;

public sealed class EmulatorConnectionStringsTests
{
    [Fact]
    public void CreateAzuriteBlobConnectionString_IncludesMappedPort()
    {
        var connectionString = EmulatorConnectionStrings.CreateAzuriteBlobConnectionString(12345);

        connectionString.Should().Contain("127.0.0.1:12345");
        connectionString.Should().Contain(EmulatorConnectionStrings.AzuriteAccountName);
    }
}
