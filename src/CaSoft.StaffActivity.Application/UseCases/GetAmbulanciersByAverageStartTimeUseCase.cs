using CaSoft.StaffActivity.Application.DTOs;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;

namespace CaSoft.StaffActivity.Application.UseCases;

public class GetAmbulanciersByAverageStartTimeUseCase
{
    private readonly IActiviteRepository _repository;

    public GetAmbulanciersByAverageStartTimeUseCase(IActiviteRepository repository)
    {
        _repository = repository;
    }

    public async Task<McpResponse<AmbulancierDebutMoyenDto>> ExecuteAsync(
        DateOnly dateFrom,
        DateOnly dateTo,
        int? top = null,
        int? agenceId = null,
        int? categorieId = null,
        CancellationToken cancellationToken = default)
    {
        var periode = new Periode(dateFrom, dateTo);

        var activites = await _repository.GetActivitesByPeriodeAsync(
            periode, agenceId, categorieId, cancellationToken: cancellationToken);

        var resultats = activites
            .GroupBy(a => a.SalarieId)
            .Select(g =>
            {
                var first = g.First();
                var starts = g.Select(a => a.HeureDebut).ToList();
                var avgTicks = (long)starts.Average(t => t.Ticks);

                return new AmbulancierDebutMoyenDto
                {
                    SalarieId = first.SalarieId,
                    Matricule = first.Matricule,
                    NomComplet = first.NomComplet,
                    AgenceId = first.AgenceId,
                    AgenceNom = first.AgenceNom,
                    HeureDebutMoyenne = new TimeOnly(avgTicks),
                    NombreJoursRetenus = g.Select(a => a.DateTravail).Distinct().Count(),
                    HeureMinimaleObservee = starts.Min(),
                    HeureMaximaleObservee = starts.Max()
                };
            })
            .OrderBy(r => r.HeureDebutMoyenne)
            .ThenBy(r => r.NomComplet)
            .ToList();

        if (top.HasValue && top.Value > 0)
            resultats = resultats.Take(top.Value).ToList();

        return new McpResponse<AmbulancierDebutMoyenDto>
        {
            CalculationMode = "average_start_time",
            DateFrom = dateFrom,
            DateTo = dateTo,
            ItemCount = resultats.Count,
            Items = resultats
        };
    }
}
