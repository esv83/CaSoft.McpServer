namespace CaSoft.StaffActivity.Application.Common;

public record McpCallContext
{
    public string CallerId { get; init; } = string.Empty;
    public string CallerRole { get; init; } = string.Empty;
    public int? AgenceIdFilter { get; init; }
    public int? SalarieIdFilter { get; init; }
}
