# Using Testcontainers to emulate Azure resources for local development and integration testing

I’ve been reading and investigating Testcontainers a bit more lately.

I’d seen it around for a while, but I hadn’t really leaned into it. Partly that was curiosity, and partly a bit of scepticism. I’m not a huge fan of Docker or containerisation being treated as the answer to every problem. In a lot of enterprise solutions, Azure Functions and App Services are more than enough, and adding containers everywhere often just creates more moving parts.

That said, Testcontainers is one of the more practical uses of containers I’ve come across.

## Why It’s Worth Paying Attention

In simple terms, Testcontainers lets you spin up real dependencies in Docker as part of a test run. Instead of mocking everything and hoping the gaps do not matter later, you start an actual service, point your code at it, run the test, and tear it down afterwards. That gives you feedback that is much closer to the real integration path.

For Azure integration work, that becomes useful quite quickly. Shared dev environments drift. Integration tests get flaky because someone else changed a queue, namespace, or storage account. Feedback loops get slower because every test run depends on cloud resources already being provisioned. Even when cost is not the biggest issue, depending on real Azure services for every integration test adds friction.

That is where Testcontainers starts to earn its keep.

## Where It Helps In Real Azure Work

For the sort of systems I tend to work on, the obvious examples are Azure Storage, Service Bus, and Event Hubs. Azurite is usually the easy first win, but the same pattern gets more interesting once you start looking at the Service Bus emulator, the Event Hubs emulator, Cosmos DB emulator support, and even local Kusto options for telemetry-heavy solutions.

- It gives each test run an isolated dependency set instead of relying on a shared dev namespace.
- It makes CI integration tests much more realistic than a stack of mocks.
- It reduces the amount of Azure plumbing you need just to validate everyday changes.

Even the first step is enough to show the idea:

```csharp
var azurite = new ContainerBuilder()
    .WithImage("mcr.microsoft.com/azure-storage/azurite:latest")
    .Build();

await azurite.StartAsync();
```

## A More Realistic End-To-End Flow

A scenario I find more interesting is an Azure Function triggered by Service Bus. A message lands on a queue, the function processes it, writes an output document to Blob Storage, and maybe calls another API or publishes a follow-up event. In a lot of teams, that flow ends up being validated manually or with very thin mocked tests. Neither gives much confidence when something important changes.

With Testcontainers, you can move much closer to a proper end-to-end check. Start the dependencies you need, send a real message, let the function run, and inspect the output. That is a far more useful signal. It does not replace cloud-based testing, but it does give you a better local safety net and a stronger CI story.

```csharp
await processor.ProcessAsync(orderAccepted, cancellationToken);
var blob = container.GetBlobClient("A12345.json");
```

## The Kind Of Starter Repo I Actually Want

The other thing I think is worth doing is treating this as a reusable bootstrap rather than a one-off sample. I’ve been putting together a starter repository in that shape. The idea is not one giant demo that tries to prove everything at once. It is a small baseline you can pull into a new integration-test project and then extend only where needed.

I’ve put the current starter here as well if anyone wants to have a look: https://github.com/PaulNichols/AzureIntegrationTestBootstrap

The starter includes a minimal .NET 8 Azure Functions isolated worker sample, a reusable testing library, and opt-in emulator profiles for Azurite, the Azure Service Bus emulator, the Azure Event Hubs emulator, the Cosmos DB emulator, and the Kusto emulator. I’ve also kept an APIM self-hosted gateway smoke-test example in mind for the edge cases where gateway behaviour matters. The point is not to start every dependency for every solution. The point is to have a sensible integration-test foundation that you can reuse instead of rebuilding the same wiring every time.

## My View On Docker Hasn’t Changed

Docker is powerful, but it is overused. A lot of solutions do not need to be fully containerised. Plenty of enterprise systems are perfectly well served by Azure Functions and App Services. In those cases, forcing everything through containers can add complexity without much payoff.

Where Testcontainers feels different is that it is a targeted use of containers with a clear return. It improves local integration testing and CI confidence without forcing you to redesign the whole solution around Kubernetes or container hosting. For event-driven systems, messaging-heavy integrations, and anything where mocking has stopped telling you enough, that is a good trade.

I would not reach for it everywhere. If the application is a simple CRUD API, a very small internal service, or still in the earliest prototype stage, it may be more setup than value. But once the integration surface becomes important, and once you care about real behaviour more than theoretical unit coverage, it starts to make sense very quickly.

## Final Thought

So my current view is fairly simple. Testcontainers are a useful addition to the toolbox, especially for Azure integration work. They let you test against something much closer to reality, without making cloud resources a hard dependency for every developer loop.

Used well, they are valuable.

Used badly, they just become another reason to over-engineer something that did not need it.

Has anyone else been using Testcontainers with Azure?

Do you prefer mocks, or do you get more value from testing against real dependencies?
