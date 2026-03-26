using Microsoft.Extensions.Logging;

namespace CaSoft.StaffActivity.Infrastructure.Logging;

public interface IMcpAuditLogger
{
    void LogToolCall(
        string callerId,
        string toolName,
        IDictionary<string, object?> parameters,
        TimeSpan duration,
        bool success,
        int itemCount,
        string? errorDetail = null);
}

public class McpAuditLogger : IMcpAuditLogger
{
    private readonly ILogger<McpAuditLogger> _logger;

    public McpAuditLogger(ILogger<McpAuditLogger> logger)
    {
        _logger = logger;
    }

    public void LogToolCall(
        string callerId,
        string toolName,
        IDictionary<string, object?> parameters,
        TimeSpan duration,
        bool success,
        int itemCount,
        string? errorDetail = null)
    {
        if (success)
        {
            _logger.LogInformation(
                "MCP Tool Call | Caller={CallerId} | Tool={ToolName} | Params={@Parameters} | Duration={Duration}ms | Status=OK | Items={ItemCount}",
                callerId, toolName, parameters, duration.TotalMilliseconds, itemCount);
        }
        else
        {
            _logger.LogWarning(
                "MCP Tool Call | Caller={CallerId} | Tool={ToolName} | Params={@Parameters} | Duration={Duration}ms | Status=ERROR | Error={ErrorDetail}",
                callerId, toolName, parameters, duration.TotalMilliseconds, errorDetail);
        }
    }
}
