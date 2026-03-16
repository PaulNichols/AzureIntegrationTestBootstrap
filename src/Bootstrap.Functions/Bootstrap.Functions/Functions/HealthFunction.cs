using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace Bootstrap.Functions.Functions;

internal sealed class HealthFunction
{
    [Function(nameof(HealthFunction))]
    public HttpResponseData Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")] HttpRequestData request)
    {
        var response = request.CreateResponse(System.Net.HttpStatusCode.OK);
        response.WriteString("Azure Integration Test Bootstrap is healthy.");
        return response;
    }
}
