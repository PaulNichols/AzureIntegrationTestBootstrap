using Xunit;

namespace Bootstrap.Testing.Tests.Infrastructure;

internal static class DockerTestGate
{
    private const string EnvironmentVariableName = "BOOTSTRAP_RUN_EMULATOR_TESTS";

    public static void SkipIfDisabled()
    {
        Skip.IfNot(
            IsEnabled(),
            $"Set {EnvironmentVariableName}=1 to run the Docker-backed emulator smoke tests.");
    }

    private static bool IsEnabled()
    {
        var value = Environment.GetEnvironmentVariable(EnvironmentVariableName);
        return value is not null &&
               (value.Equals("1", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                value.Equals("yes", StringComparison.OrdinalIgnoreCase));
    }
}
