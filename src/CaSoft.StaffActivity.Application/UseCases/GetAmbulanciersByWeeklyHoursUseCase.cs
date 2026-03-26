using CaSoft.StaffActivity.Application.DTOs;
using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;

namespace CaSoft.StaffActivity.Application.UseCases;

public class GetAmbulanciersByWeeklyHoursUseCase
{
    private readonly IActiviteRepository _repository;

    public GetAmbulanciersByWeeklyHoursUseCase(IActiviteRepository repository)
    {
        _repository = repository;
    }

    public async Task<McpResponse<AmbulancierClassementDto>> ExecuteAsync(
        DateOnly weekStart,
        DateOnly weekEnd,
        int? agenceId = null,
        int? categorieId = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var periode = new Periode(weekStart, weekEnd);

        var activites = await _repository.GetActivitesByPeriodeAsync(
            periode, agenceId, categorieId, includeInactive, cancellationToken);

        var classement = activites
            .GroupBy(a => a.SalarieId)
            .Select(g =>
            {
                var first = g.First();
                var totalHeures = g.Sum(a => a.NombreHeures);
                var jours = g.Select(a => a.DateTravail).Distinct().Count();

                return new AmbulancierClassementDto
                {
                    SalarieId = first.SalarieId,
                    Matricule = first.Matricule,
                    NomComplet = first.NomComplet,
                    AgenceId = first.AgenceId,
                    AgenceNom = first.AgenceNom,
                    TotalHeures = totalHeures,
                    NombreJoursTravailles = jours,
                    HeureDebutLaPlusTot = g.Min(a => a.HeureDebut),
                    HeureDebutMoyenne = null,
                    MoyenneHeures = jours > 0 ? totalHeures / jours : 0,
                    NombreSemainesConsiderees = 1
                };
            })
            .OrderByDescending(c => c.TotalHeures)
            .ThenBy(c => c.NomComplet)
            .ToList();

        return new McpResponse<AmbulancierClassementDto>
        {
            CalculationMode = "weekly_hours_ranking",
            DateFrom = weekStart,
            DateTo = weekEnd,
            ItemCount = classement.Count,
            Items = classement
        };
    }
}
