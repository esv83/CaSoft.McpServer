using CaSoft.StaffActivity.Application.DTOs;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;

namespace CaSoft.StaffActivity.Application.UseCases;

public class GetAmbulanciersByAverageHoursUseCase
{
    private readonly IActiviteRepository _repository;

    public GetAmbulanciersByAverageHoursUseCase(IActiviteRepository repository)
    {
        _repository = repository;
    }

    public async Task<McpResponse<AmbulancierClassementDto>> ExecuteAsync(
        DateOnly dateFrom,
        DateOnly dateTo,
        GroupBy groupBy,
        SortDirection sortDirection = SortDirection.Desc,
        int? agenceId = null,
        int? categorieId = null,
        CancellationToken cancellationToken = default)
    {
        var periode = new Periode(dateFrom, dateTo);

        var activites = await _repository.GetActivitesByPeriodeAsync(
            periode, agenceId, categorieId, cancellationToken: cancellationToken);

        var classement = activites
            .GroupBy(a => a.SalarieId)
            .Select(g =>
            {
                var first = g.First();
                var totalHeures = g.Sum(a => a.NombreHeures);
                var jours = g.Select(a => a.DateTravail).Distinct().Count();
                var semaines = g.Select(a => a.SemaineReference).Distinct().Count();

                int nombreUnites = groupBy switch
                {
                    GroupBy.Day => jours,
                    GroupBy.Week => semaines,
                    GroupBy.Month => g.Select(a => a.MoisReference).Distinct().Count(),
                    _ => jours
                };

                var moyenne = nombreUnites > 0 ? totalHeures / nombreUnites : 0;

                return new AmbulancierClassementDto
                {
                    SalarieId = first.SalarieId,
                    Matricule = first.Matricule,
                    NomComplet = first.NomComplet,
                    AgenceId = first.AgenceId,
                    AgenceNom = first.AgenceNom,
                    TotalHeures = totalHeures,
                    MoyenneHeures = moyenne,
                    NombreJoursTravailles = jours,
                    NombreSemainesConsiderees = semaines,
                    HeureDebutLaPlusTot = g.Min(a => a.HeureDebut),
                    HeureDebutMoyenne = null
                };
            })
            .ToList();

        classement = sortDirection == SortDirection.Desc
            ? classement.OrderByDescending(c => c.MoyenneHeures).ThenBy(c => c.NomComplet).ToList()
            : classement.OrderBy(c => c.MoyenneHeures).ThenBy(c => c.NomComplet).ToList();

        return new McpResponse<AmbulancierClassementDto>
        {
            CalculationMode = $"average_hours_by_{groupBy.ToString().ToLowerInvariant()}",
            DateFrom = dateFrom,
            DateTo = dateTo,
            ItemCount = classement.Count,
            Items = classement
        };
    }
}
