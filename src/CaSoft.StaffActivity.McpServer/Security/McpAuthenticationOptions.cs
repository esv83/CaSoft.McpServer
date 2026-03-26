namespace CaSoft.StaffActivity.McpServer.Security;

public class McpAuthenticationOptions
{
    public const string SectionName = "McpAuthentication";

    public string Scheme { get; set; } = "ApiKey";
    public string HeaderName { get; set; } = "X-MCP-API-Key";
    public List<McpClientCredential> AllowedClients { get; set; } = [];
}

public class McpClientCredential
{
    public string ClientId { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? AgenceId { get; set; }
    public int? SalarieId { get; set; }
}
