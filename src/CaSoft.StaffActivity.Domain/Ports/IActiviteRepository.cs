using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.ValueObjects;

namespace CaSoft.StaffActivity.Domain.Ports;

public interface IActiviteRepository
{
    Task<IReadOnlyList<ActiviteJour>> GetActivitesByPeriodeAsync(
        Periode periode,
        int? agenceId = null,
        int? categorieId = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActiviteJour>> GetActivitesBySalarieAsync(
        int salarieId,
        Periode periode,
        CancellationToken cancellationToken = default);

    Task<bool> AmbulancierExistsAsync(
        int salarieId,
        CancellationToken cancellationToken = default);
}
