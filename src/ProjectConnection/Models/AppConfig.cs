namespace ProjectConnection.Models;

public record AppConfig
{
    public string? Environment { get; init; }
    public string? AppVersion { get; init; }
    public string? AppName { get; init; }
}
