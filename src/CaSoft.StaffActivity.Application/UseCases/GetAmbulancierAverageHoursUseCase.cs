using CaSoft.StaffActivity.Application.DTOs;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;

namespace CaSoft.StaffActivity.Application.UseCases;

public class GetAmbulancierAverageHoursUseCase
{
    private readonly IActiviteRepository _repository;

    public GetAmbulancierAverageHoursUseCase(IActiviteRepository repository)
    {
        _repository = repository;
    }

    public async Task<AmbulancierMoyenneDto> ExecuteAsync(
        int ambulancierId,
        DateOnly dateFrom,
        DateOnly dateTo,
        GroupBy groupBy,
        CancellationToken cancellationToken = default)
    {
        var periode = new Periode(dateFrom, dateTo);

        if (!await _repository.AmbulancierExistsAsync(ambulancierId, cancellationToken))
            throw new KeyNotFoundException($"Ambulancier avec l'identifiant {ambulancierId} introuvable.");

        var activites = await _repository.GetActivitesBySalarieAsync(
            ambulancierId, periode, cancellationToken);

        if (activites.Count == 0)
        {
            var nomComplet = string.Empty;
            return new AmbulancierMoyenneDto
            {
                SalarieId = ambulancierId,
                NomComplet = nomComplet,
                DateDebut = dateFrom,
                DateFin = dateTo,
                UniteMoyenne = groupBy.ToString().ToLowerInvariant(),
                TotalHeures = 0,
                ValeurMoyenne = 0,
                NombreUnites = 0
            };
        }

        var first = activites.First();
        var totalHeures = activites.Sum(a => a.NombreHeures);

        int nombreUnites = groupBy switch
        {
            GroupBy.Day => activites.Select(a => a.DateTravail).Distinct().Count(),
            GroupBy.Week => activites.Select(a => a.SemaineReference).Distinct().Count(),
            GroupBy.Month => activites.Select(a => a.MoisReference).Distinct().Count(),
            _ => throw new ArgumentOutOfRangeException(nameof(groupBy), "Valeur groupBy invalide.")
        };

        var moyenne = nombreUnites > 0 ? totalHeures / nombreUnites : 0;

        return new AmbulancierMoyenneDto
        {
            SalarieId = ambulancierId,
            NomComplet = first.NomComplet,
            DateDebut = dateFrom,
            DateFin = dateTo,
            UniteMoyenne = groupBy.ToString().ToLowerInvariant(),
            TotalHeures = totalHeures,
            ValeurMoyenne = moyenne,
            NombreUnites = nombreUnites
        };
    }
}
