using CaSoft.StaffActivity.Application.DTOs;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;

namespace CaSoft.StaffActivity.Application.UseCases;

public class GetAmbulanciersByEarliestStartUseCase
{
    private readonly IActiviteRepository _repository;

    public GetAmbulanciersByEarliestStartUseCase(IActiviteRepository repository)
    {
        _repository = repository;
    }

    public async Task<McpResponse<AmbulancierDebutTotDto>> ExecuteAsync(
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
                var earliest = g.OrderBy(a => a.HeureDebut).First();

                return new AmbulancierDebutTotDto
                {
                    SalarieId = first.SalarieId,
                    Matricule = first.Matricule,
                    NomComplet = first.NomComplet,
                    AgenceId = first.AgenceId,
                    AgenceNom = first.AgenceNom,
                    HeureDebutLaPlusTot = earliest.HeureDebut,
                    DateObservation = earliest.DateTravail,
                    NombreJoursRetenus = g.Select(a => a.DateTravail).Distinct().Count()
                };
            })
            .OrderBy(r => r.HeureDebutLaPlusTot)
            .ThenBy(r => r.NomComplet)
            .ToList();

        if (top.HasValue && top.Value > 0)
            resultats = resultats.Take(top.Value).ToList();

        return new McpResponse<AmbulancierDebutTotDto>
        {
            CalculationMode = "earliest_observed_start",
            DateFrom = dateFrom,
            DateTo = dateTo,
            ItemCount = resultats.Count,
            Items = resultats
        };
    }
}
