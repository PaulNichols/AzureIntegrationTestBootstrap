namespace Bootstrap.Testing;

public static class EmulatorConnectionStrings
{
    public const string AzuriteAccountName = "devstoreaccount1";
    public const string AzuriteAccountKey = "Eby8vdM02xNOcqFlqUwJPLlmEtlCDXJ1OUzFT50uSRZ6IFsuFq2UVErCz4I6tq/K1SZFPTOtr/KBHBeksoGMGw==";
    public const string DevelopmentSasKey = "SAS_KEY_VALUE";
    public const string CosmosEmulatorKey = "C2y6yDjf5/R+ob0N8A7Cgv30VRDJIWEHLM+4QDU5DE2nQ9nDuVTqobD4b8mGGyPMbIZnqyMsEcaGQy67XIw/Jw==";

    public static string CreateAzuriteBlobConnectionString(int blobPort) =>
        $"DefaultEndpointsProtocol=http;AccountName={AzuriteAccountName};AccountKey={AzuriteAccountKey};BlobEndpoint=http://127.0.0.1:{blobPort}/{AzuriteAccountName};";

    public static string CreateServiceBusConnectionString(string host, int port) =>
        $"Endpoint=sb://{host}:{port};SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey={DevelopmentSasKey};UseDevelopmentEmulator=true;";

    public static string CreateEventHubsConnectionString(string host, int port) =>
        $"Endpoint=sb://{host}:{port};SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey={DevelopmentSasKey};UseDevelopmentEmulator=true;";

    public static Uri CreateCosmosEndpoint(int port) => new($"https://127.0.0.1:{port}/");
}
