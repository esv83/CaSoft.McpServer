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
public static class GetAmbulanciersByAverageHoursTool
{
    [McpServerTool("get_ambulanciers_by_average_hours"),
     Description("Retourne la liste des ambulanciers classee par moyenne d'heures sur une periode donnee, selon un mode de regroupement (day, week, month).")]
    public static async Task<string> ExecuteAsync(
        IMcpAuditLogger auditLogger,
        GetAmbulanciersByAverageHoursUseCase useCase,
        [Description("Date de debut de periode (format: yyyy-MM-dd)"), Required] string dateFrom,
        [Description("Date de fin de periode (format: yyyy-MM-dd)"), Required] string dateTo,
        [Description("Mode de regroupement: day, week ou month"), Required] string groupBy,
        [Description("Direction du tri: asc ou desc (defaut: desc)")] string sortDirection = "desc",
        [Description("Identifiant de l'agence (optionnel)")] int? agenceId = null,
        [Description("Identifiant de la categorie (optionnel)")] int? categorieId = null)
    {
        var sw = Stopwatch.StartNew();
        var parameters = new Dictionary<string, object?>
        {
            ["dateFrom"] = dateFrom,
            ["dateTo"] = dateTo,
            ["groupBy"] = groupBy,
            ["sortDirection"] = sortDirection,
            ["agenceId"] = agenceId,
            ["categorieId"] = categorieId
        };

        try
        {
            var from = DateOnly.Parse(dateFrom);
            var to = DateOnly.Parse(dateTo);
            var group = Enum.Parse<GroupBy>(groupBy, ignoreCase: true);
            var sort = Enum.Parse<SortDirection>(sortDirection, ignoreCase: true);

            var result = await useCase.ExecuteAsync(from, to, group, sort, agenceId, categorieId);

            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulanciers_by_average_hours", parameters, sw.Elapsed, true, result.ItemCount);

            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulanciers_by_average_hours", parameters, sw.Elapsed, false, 0, ex.Message);
            throw;
        }
    }
}
