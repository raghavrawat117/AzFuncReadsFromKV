
public class RedisConfig
{
    public static readonly string SectionName = "RedisConfig";
    public string Endpoint { get; set; }
    public int Port { get; set; }
    public string User { get; set; }
    public string Password { get; set; }
}

public class AzureConfig
{
    public static readonly string SectionName = "AzureConfig";
    public string TenantId { get; set; }
    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string KeyVaultUrl { get; set; }
}