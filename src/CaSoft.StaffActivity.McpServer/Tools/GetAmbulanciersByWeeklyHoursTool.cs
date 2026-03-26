using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text.Json;
using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Infrastructure.Logging;
using ModelContextProtocol.Server;

namespace CaSoft.StaffActivity.McpServer.Tools;

[McpServerToolType]
public static class GetAmbulanciersByWeeklyHoursTool
{
    [McpServerTool("get_ambulanciers_by_weekly_hours"),
     Description("Retourne la liste des ambulanciers classes par nombre total d'heures sur une semaine donnee, en ordre decroissant.")]
    public static async Task<string> ExecuteAsync(
        IMcpAuditLogger auditLogger,
        GetAmbulanciersByWeeklyHoursUseCase useCase,
        [Description("Date de debut de semaine (format: yyyy-MM-dd)"), Required] string weekStart,
        [Description("Date de fin de semaine (format: yyyy-MM-dd)"), Required] string weekEnd,
        [Description("Identifiant de l'agence (optionnel)")] int? agenceId = null,
        [Description("Identifiant de la categorie (optionnel)")] int? categorieId = null,
        [Description("Inclure les inactifs (optionnel, defaut: false)")] bool includeInactive = false)
    {
        var sw = Stopwatch.StartNew();
        var parameters = new Dictionary<string, object?>
        {
            ["weekStart"] = weekStart,
            ["weekEnd"] = weekEnd,
            ["agenceId"] = agenceId,
            ["categorieId"] = categorieId,
            ["includeInactive"] = includeInactive
        };

        try
        {
            var start = DateOnly.Parse(weekStart);
            var end = DateOnly.Parse(weekEnd);

            var result = await useCase.ExecuteAsync(start, end, agenceId, categorieId, includeInactive);

            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulanciers_by_weekly_hours", parameters, sw.Elapsed, true, result.ItemCount);

            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulanciers_by_weekly_hours", parameters, sw.Elapsed, false, 0, ex.Message);
            throw;
        }
    }
}
