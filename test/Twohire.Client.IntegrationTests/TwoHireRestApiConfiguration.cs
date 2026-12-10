using System;

namespace Withywoods.Twohire.Client.IntegrationTests;

public class TwoHireRestApiConfiguration(string environmentName) : ITwohireClientConfiguration
{
    // runs the sandbox tests only where their variables are set, as a CI run holds none
    public static bool IsDefined =>
        Environment.GetEnvironmentVariable(
            $"Twohire__{Environment.GetEnvironmentVariable("Environment") ?? "Sandbox"}__BaseUrl") is not null;

    public string HttpClientName => "TwoHire";

    public string BaseUrl => GetEnvironmentVariable("BaseUrl");

    public string Version => GetEnvironmentVariable("ApiVersion");

    public string ServiceToken => GetEnvironmentVariable("ServiceToken");

    public string Username => GetEnvironmentVariable("Username");

    public string Password => GetEnvironmentVariable("Password");

    private string GetEnvironmentVariable(string name)
    {
        var variableName = $"Twohire__{environmentName}__{name}";
        return Environment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.Process)
               ?? throw new InvalidOperationException($"Environment variable {variableName} was not found.");
    }
}
