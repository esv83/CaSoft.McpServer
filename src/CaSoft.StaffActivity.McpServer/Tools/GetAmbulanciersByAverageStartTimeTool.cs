using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Text.Json;
using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Infrastructure.Logging;
using ModelContextProtocol.Server;

namespace CaSoft.StaffActivity.McpServer.Tools;

[McpServerToolType]
public static class GetAmbulanciersByAverageStartTimeTool
{
    [McpServerTool("get_ambulanciers_by_average_start_time"),
     Description("Retourne les ambulanciers classes par heure moyenne de debut sur une periode. Repond a la logique 'commence en moyenne le plus tot'.")]
    public static async Task<string> ExecuteAsync(
        IMcpAuditLogger auditLogger,
        GetAmbulanciersByAverageStartTimeUseCase useCase,
        [Description("Date de debut de periode (format: yyyy-MM-dd)"), Required] string dateFrom,
        [Description("Date de fin de periode (format: yyyy-MM-dd)"), Required] string dateTo,
        [Description("Nombre maximum de resultats (optionnel)")] int? top = null,
        [Description("Identifiant de l'agence (optionnel)")] int? agenceId = null,
        [Description("Identifiant de la categorie (optionnel)")] int? categorieId = null)
    {
        var sw = Stopwatch.StartNew();
        var parameters = new Dictionary<string, object?>
        {
            ["dateFrom"] = dateFrom,
            ["dateTo"] = dateTo,
            ["top"] = top,
            ["agenceId"] = agenceId,
            ["categorieId"] = categorieId
        };

        try
        {
            var from = DateOnly.Parse(dateFrom);
            var to = DateOnly.Parse(dateTo);

            var result = await useCase.ExecuteAsync(from, to, top, agenceId, categorieId);

            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulanciers_by_average_start_time", parameters, sw.Elapsed, true, result.ItemCount);

            return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            sw.Stop();
            auditLogger.LogToolCall("mcp-client", "get_ambulanciers_by_average_start_time", parameters, sw.Elapsed, false, 0, ex.Message);
            throw;
        }
    }
}
