namespace CaSoft.StaffActivity.Application.DTOs;

public record McpResponse<T>
{
    public string CalculationMode { get; init; } = string.Empty;
    public DateOnly DateFrom { get; init; }
    public DateOnly DateTo { get; init; }
    public int ItemCount { get; init; }
    public IReadOnlyList<T> Items { get; init; } = [];
}
