namespace XXXYYYZZZ.Infrastructure.Configuration;

public sealed class DatabaseOptions
{
    public const string SectionName = "ConnectionStrings";
    public const string DefaultServerVersion = "8.0.36-mysql";

    public string DefaultConnection { get; set; } = string.Empty;
    public string ServerVersion { get; set; } = DefaultServerVersion;
}
