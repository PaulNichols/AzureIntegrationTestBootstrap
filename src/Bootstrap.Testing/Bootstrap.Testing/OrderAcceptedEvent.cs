namespace Bootstrap.Testing;

public sealed record OrderAcceptedEvent(
    string OrderId,
    string CustomerId,
    decimal Amount,
    DateTimeOffset AcceptedAtUtc);
