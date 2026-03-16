using System.Text.Json;
using Bootstrap.Testing;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace Bootstrap.Functions.Functions;

internal sealed class OrderAcceptedFunction(
    OrderAcceptedProcessor processor,
    ILogger<OrderAcceptedFunction> logger)
{
    [Function(nameof(OrderAcceptedFunction))]
    public async Task RunAsync(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "orders/accepted")] HttpRequestData request,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(request.Body);
        var requestBody = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        var order = JsonSerializer.Deserialize<OrderAcceptedEvent>(requestBody);
        ArgumentNullException.ThrowIfNull(order);

        logger.LogInformation("Processing order {OrderId} for customer {CustomerId}.", order.OrderId, order.CustomerId);
        await processor.ProcessAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
