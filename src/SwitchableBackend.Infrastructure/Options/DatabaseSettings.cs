namespace SwitchableBackend.Infrastructure.Options;

public class DatabaseSettings
{
    public string Provider { get; set; } = string.Empty;
    public string ConnectionString { get; set; } = string.Empty;
}
