using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text.Json;
using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Domain.ValueObjects;
using CaSoft.StaffActivity.Infrastructure.Logging;
using ModelContextProtocol.Server;

namespace CaSoft.StaffActivity.McpServer.Tools;

[McpServerToolType]
public static class GetAmbulancierAverageHoursTool
{
    [McpServerTool("get_ambulancier_average_hours"),
     Description("Calcule la moyenne d'heures d'un ambulancier donne sur une periode, selon un mode de regroupement (day, week, month).")]
    public static async Task<string> ExecuteAsync(
        IMcpAuditLogger auditLogger,
        GetAmbulancierAverageHoursUseCase useCase,
        [Description("Identifiant de l'ambulancier"), Required] int ambulancierId,
        [Description("Date de debut de periode (format: yyyy-MM-dd)"), Required] string dateFrom,
        [Description("Date de fin de periode (format: yyyy-MM-dd)"), Required] string dateTo,
        [Description("Mode de regroupement: day, week ou month"), Required] string groupBy)
    {
        var sw = Stopwatch.StartNew();
        var parameters = new Dictionary<string, object?>
        {
            ["ambulancierId"] = ambulancierId,
            ["dateFrom"] = dateFrom,
            ["dateTo"] = dateTo,
            ["groupBy"] = groupBy
        };

        try
        {
            var from = DateOnly.Parse(dateFrom);
            var to = DateOnly.Parse(dateTo);
            var group = Enum.Parse<GroupBy>(groupBy, ignoreCase: true);

            var result = await useCase.ExecuteAsync(ambulancierId, from, to, group);

            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulancier_average_hours", parameters, sw.Elapsed, true, 1);

            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulancier_average_hours", parameters, sw.Elapsed, false, 0, ex.Message);
            throw;
        }
    }
}
