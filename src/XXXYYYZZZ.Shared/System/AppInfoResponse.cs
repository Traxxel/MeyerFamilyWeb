namespace XXXYYYZZZ.Shared.System;

public sealed class AppInfoResponse
{
    public string ApplicationName { get; set; } = string.Empty;
    public string EnvironmentName { get; set; } = string.Empty;
    public DateTimeOffset ServerTimeUtc { get; set; }
    public string Version { get; set; } = string.Empty;
}
