using System.Text.Json;
using Azure.Storage.Blobs;

namespace Bootstrap.Testing;

public sealed class OrderAcceptedProcessor(BlobContainerClient containerClient)
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public async Task ProcessAsync(OrderAcceptedEvent order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        await containerClient.CreateIfNotExistsAsync(cancellationToken: cancellationToken).ConfigureAwait(false);

        using var stream = new MemoryStream(JsonSerializer.SerializeToUtf8Bytes(order, SerializerOptions));
        await containerClient.UploadBlobAsync($"{order.OrderId}.json", stream, cancellationToken).ConfigureAwait(false);
    }
}
