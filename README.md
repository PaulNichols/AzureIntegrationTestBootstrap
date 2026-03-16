# Azure Integration Test Bootstrap

This repository is a reusable starting point for Azure integration testing on .NET 8.

It is designed for the kind of project where you want a small, dependable baseline you can pull into a new solution, then opt into heavier emulators only when they genuinely add value.

The repo deliberately keeps a pragmatic line:

- Azurite is the default local dependency.
- Service Bus, Event Hubs, Cosmos DB, and Kusto are included as opt-in emulator examples.
- APIM self-hosted gateway is documented as an advanced smoke scenario, not a full offline emulator.
- Durable Task Scheduler emulator is intentionally not included.

## What this repo includes

- `src/Bootstrap.Functions`
  - Minimal .NET 8 Azure Functions isolated worker app.
  - A health endpoint and a simple order-processing example.
- `src/Bootstrap.Testing`
  - Reusable connection-string helpers.
  - Shared sample types and a small processing component.
- `tests/Bootstrap.Testing.Tests`
  - One baseline non-Docker test.
  - Docker-backed emulator smoke tests for Azurite, Service Bus emulator, Event Hubs emulator, Cosmos DB emulator, and Kusto emulator.
- `eng/docker`
  - Compose examples for Service Bus emulator, Event Hubs emulator, and Kusto emulator.
- `examples/apim-selfhosted-gateway-smoke`
  - Guidance for APIM self-hosted gateway smoke testing.
- `examples/functions-container-hosting`
  - A minimal Dockerfile example for container-hosting the sample Functions app.

## Prerequisites

- .NET 8 SDK
- Docker Desktop
- Optional: Azure Functions Core Tools if you want to run the sample Functions app with `func start`

## Quick start

Clone the repo, then run:

```powershell
dotnet build .\AzureIntegrationTestBootstrap.slnx -c Release
dotnet test .\AzureIntegrationTestBootstrap.slnx -c Release
```

The default test run is safe for a normal clone. Docker-backed smoke tests are skipped unless you explicitly opt in.

## Running the emulator smoke tests

Set the opt-in flag first:

```powershell
$env:BOOTSTRAP_RUN_EMULATOR_TESTS = "1"
```

Run all smoke tests:

```powershell
dotnet test .\tests\Bootstrap.Testing.Tests\Bootstrap.Testing.Tests\Bootstrap.Testing.Tests.csproj -c Release --filter Category=Docker
```

Run a specific emulator test:

```powershell
dotnet test .\tests\Bootstrap.Testing.Tests\Bootstrap.Testing.Tests\Bootstrap.Testing.Tests.csproj -c Release --filter FullyQualifiedName~AzuriteArchiveTests
```

## Reusing this in a new project

The intended workflow is:

1. Copy or reference `src/Bootstrap.Testing` into your new solution.
2. Keep the fixture pattern from `tests/Bootstrap.Testing.Tests`.
3. Remove the emulators you do not need.
4. Rename the sample types and processing classes to match the new domain.
5. Leave Azurite in place unless you have a good reason not to.

If you are starting a new Visual Studio solution, the most reusable pieces are:

- `EmulatorConnectionStrings`
- the fixture classes under `tests/Bootstrap.Testing.Tests/Fixtures`
- the Docker opt-in gate under `tests/Bootstrap.Testing.Tests/Infrastructure`

## Profiles included

### Azurite

- Best first choice for local integration work.
- Gives you a real Blob/Queue/Table-compatible dependency without needing an Azure subscription.
- The repo includes a working blob round-trip smoke test.

### Azure Service Bus emulator

- Good for queue and topic contract validation.
- Requires SQL Server as a sidecar dependency.
- The repo includes a startup smoke fixture and compose example.

### Azure Event Hubs emulator

- Useful for event-driven local development.
- Depends on Azurite for metadata/blob storage.
- The repo includes a startup smoke fixture and compose example.

### Azure Cosmos DB emulator

- Useful when the integration needs document storage or stateful workflow support.
- The repo uses the Linux container image and gateway mode.
- Expect certificate handling to matter in tests.

### Azure Data Explorer / Kusto emulator

- Useful for query and local analytics validation.
- Good for local KQL smoke tests.
- Not a full replacement for managed ingestion or production security behaviour.

### APIM self-hosted gateway

- Included as a documented smoke profile only.
- This is not a true offline emulator.
- You still need a real APIM instance and control-plane connectivity.

### Azure Functions container hosting

- Included as a hosting example, not as an emulator.
- Useful if you want your integration harness to exercise the Functions app in a container instead of running the local worker directly.

## Docker compose examples

The `eng/docker` folder includes working-style examples for:

- `servicebus`
- `eventhubs`
- `kusto`

They are intended as reference material and local operator convenience, not as the only way to run the tests.

## Validation status

This repo is meant to be clone-friendly first and emulator-heavy second.

- `dotnet build` is expected to pass on a clean clone.
- `dotnet test` is expected to pass on a clean clone without Docker.
- The Docker-backed suite is opt-in because emulator behaviour varies more than normal unit/integration test infrastructure.

## Useful commands

Build the solution:

```powershell
dotnet build .\AzureIntegrationTestBootstrap.slnx -c Release
```

Run the sample Functions app:

```powershell
func start --script-root .\src\Bootstrap.Functions\Bootstrap.Functions
```

Start the Service Bus emulator manually:

```powershell
docker compose -f .\eng\docker\servicebus\docker-compose.yml up
```

Start the Event Hubs emulator manually:

```powershell
docker compose -f .\eng\docker\eventhubs\docker-compose.yml up
```

Start the Kusto emulator manually:

```powershell
docker compose -f .\eng\docker\kusto\docker-compose.yml up
```
