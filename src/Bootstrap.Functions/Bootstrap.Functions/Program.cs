using Bootstrap.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        services.AddSingleton<OrderAcceptedProcessor>();
    })
    .Build();

await host.RunAsync().ConfigureAwait(false);
