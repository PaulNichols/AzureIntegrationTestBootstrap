# Using Testcontainers to emulate Azure resources for local development and integration testing

I’ve been reading and investigating Testcontainers a bit more lately.

I’d seen it around for a while, but I hadn’t really leaned into it. Partly that was curiosity, and partly a bit of scepticism. I’m not a huge fan of Docker or containerisation being treated as the answer to every problem. In a lot of enterprise solutions, Azure Functions and App Services are more than enough, and adding containers everywhere often just creates more moving parts.

That said, Testcontainers is one of the more practical uses of containers I’ve come across.

In simple terms, Testcontainers lets you spin up real dependencies in Docker as part of your test run. Instead of mocking absolutely everything, you start an actual service, point your code at it, run the test, and tear it down again afterwards. You still get fast feedback, but the test is much closer to the real integration path.

For Azure development, that becomes useful quite quickly.

The pain points are familiar enough. Shared dev environments drift. Integration tests get flaky because someone else changed a queue, namespace, or storage account. Feedback loops get slower because every test run depends on cloud resources already being provisioned. Even when cost is not the biggest issue, depending on real Azure services for every integration test adds friction.

That is where Testcontainers starts to look worthwhile.

For the sort of work I tend to do, the most obvious examples are Azure Storage, Service Bus, and Event Hubs. If I can run those dependencies locally, in isolation, and in a repeatable way, I get far more confidence than I would from a pile of mocks and a vague promise that it “works in dev”.

A realistic scenario might be an Azure Function triggered by Service Bus. A message lands on a queue, the function processes it, writes an output document to Blob Storage, and maybe calls another API or publishes a follow-up event. In a lot of teams, that flow ends up being validated manually or with very thin mocked tests. Neither gives much confidence when something important changes.

With Testcontainers, you can move much closer to a proper end-to-end check. Start the dependencies you need, send a real message, let the function run, and inspect the output. That is a far more useful signal.

For Azure Storage, Azurite is still the obvious first win. It is lightweight, easy to justify, and works well as the baseline local dependency.

```csharp
var azurite = new ContainerBuilder("mcr.microsoft.com/azure-storage/azurite:latest")
    .WithCommand("azurite", "--blobHost", "0.0.0.0", "--queueHost", "0.0.0.0", "--tableHost", "0.0.0.0", "--skipApiVersionCheck")
    .WithPortBinding(10000, true)
    .WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(10000))
    .Build();

await azurite.StartAsync();

var connectionString = EmulatorConnectionStrings.CreateAzuriteBlobConnectionString(
    azurite.GetMappedPublicPort(10000));
```

And a simple integration-style test can then run a real processing path:

```csharp
var serviceClient = new BlobServiceClient(
    connectionString,
    new BlobClientOptions(BlobClientOptions.ServiceVersion.V2023_11_03));

var container = serviceClient.GetBlobContainerClient("processed-orders");
var processor = new OrderAcceptedProcessor(container);

var order = new OrderAcceptedEvent("A12345", "C100", 42.75m, DateTimeOffset.UtcNow);
await processor.ProcessAsync(order, CancellationToken.None);

var blob = container.GetBlobClient($"{order.OrderId}.json");
var download = await blob.DownloadContentAsync();
```

That is not theory. It is a realistic pattern for validating integration behaviour without relying on a shared Azure environment for every change.

The other thing I think is worth doing is treating this as a reusable bootstrap, not a one-off sample. I have been putting together a starter repository in that shape.

The idea is not one giant demo that tries to prove everything at once. It is a small baseline you can pull into a new integration project and then extend only where needed.

The repo structure looks roughly like this:

- a minimal .NET 8 Azure Functions isolated worker sample
- a reusable `Bootstrap.Testing` library with connection-string helpers and shared sample types
- a test project with opt-in Docker-backed smoke tests
- compose examples for Service Bus emulator, Event Hubs emulator, and Kusto
- optional examples for APIM self-hosted gateway smoke testing and Functions container hosting

The included emulator profiles are:

- Azurite
- Azure Service Bus emulator
- Azure Event Hubs emulator
- Azure Cosmos DB emulator
- Azure Data Explorer / Kusto emulator

I have deliberately left out Durable Task Scheduler emulator because I wanted this to stay focused on the core Azure integration dependencies I would realistically pull into new projects.

This is also where my view on Docker stays fairly balanced.

Docker is powerful, but it is overused. A lot of solutions do not need to be fully containerised. Plenty of enterprise systems are perfectly well served by Azure Functions and App Services. In those cases, forcing everything through containers can add complexity without much payoff.

Where Testcontainers is different is that it gives you a targeted use of containers with a clear return. It improves local integration testing and CI confidence without forcing you to redesign the whole solution around Kubernetes or container hosting.

For me, Testcontainers are worth it when:

- you are doing genuine integration testing
- you are working with event-driven systems
- you want repeatable CI validation
- mocking is no longer telling you enough

They are probably not worth it when:

- the application is a simple CRUD API
- the project is very small
- you are still in an early prototype stage
- the extra emulator setup adds more noise than value

So my current view is fairly simple. Testcontainers are a useful addition to the toolbox, especially for Azure integration work. They let you test against something much closer to reality, without making cloud resources a hard dependency for every developer loop.

Used well, they are valuable.

Used badly, they just become another reason to over-engineer something that did not need it.

Has anyone else been using Testcontainers with Azure?

Do you prefer mocks, or do you get more value from testing against real dependencies?
