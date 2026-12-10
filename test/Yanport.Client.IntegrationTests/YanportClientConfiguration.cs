using System;

namespace Withywoods.Yanport.Client.IntegrationTests;

public class YanportClientConfiguration(string environmentName)
    : IYanportClientConfiguration
{
    // runs the sandbox tests only where their variables are set, as a CI run holds none
    public static bool IsDefined =>
        Environment.GetEnvironmentVariable(
            $"Yanport__{Environment.GetEnvironmentVariable("Environment") ?? "Sandbox"}__BaseUrl") is not null;

    public string HttpClientName => "Yanport";

    public string BaseUrl => GetEnvironmentVariable("BaseUrl");

    public string Token => GetEnvironmentVariable("Token");

    private string GetEnvironmentVariable(string name)
    {
        var variableName = $"Yanport__{environmentName}__{name}";
        return Environment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.Process)
               ?? throw new InvalidOperationException($"Environment variable {variableName} was not found.");
    }
}
