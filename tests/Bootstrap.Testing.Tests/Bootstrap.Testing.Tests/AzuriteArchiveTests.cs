using Azure.Storage.Blobs;
using Bootstrap.Testing;
using Bootstrap.Testing.Tests.Fixtures;
using Bootstrap.Testing.Tests.Infrastructure;
using FluentAssertions;

namespace Bootstrap.Testing.Tests;

public sealed class AzuriteArchiveTests
{
    [SkippableFact]
    [Trait("Category", "Docker")]
    public async Task ProcessAsync_WritesBlobPayloadToAzurite()
    {
        DockerTestGate.SkipIfDisabled();

        var fixture = new AzuriteFixture();
        await fixture.InitializeAsync().ConfigureAwait(false);

        try
        {
            var serviceClient = new BlobServiceClient(
                fixture.BlobConnectionString,
                new BlobClientOptions(BlobClientOptions.ServiceVersion.V2023_11_03));
            var container = serviceClient.GetBlobContainerClient("processed-orders");
            var processor = new OrderAcceptedProcessor(container);
            var order = new OrderAcceptedEvent("A12345", "C100", 42.75m, DateTimeOffset.UtcNow);

            await processor.ProcessAsync(order, CancellationToken.None).ConfigureAwait(false);

            var blob = container.GetBlobClient($"{order.OrderId}.json");
            var download = await blob.DownloadContentAsync().ConfigureAwait(false);
            var payload = download.Value.Content.ToString();

            payload.Should().Contain(order.OrderId);
            payload.Should().Contain(order.CustomerId);
        }
        finally
        {
            await fixture.DisposeAsync().ConfigureAwait(false);
        }
    }
}
