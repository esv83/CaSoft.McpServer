using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;
using CaSoft.StaffActivity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CaSoft.StaffActivity.Infrastructure.Repositories;

public class ActiviteRepository : IActiviteRepository
{
    private readonly StaffActivityDbContext _context;

    public ActiviteRepository(StaffActivityDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ActiviteJour>> GetActivitesByPeriodeAsync(
        Periode periode,
        int? agenceId = null,
        int? categorieId = null,
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var query = _context.ActivitesJour
            .Where(a => a.DateTravail >= periode.DateFrom && a.DateTravail <= periode.DateTo);

        if (agenceId.HasValue)
            query = query.Where(a => a.AgenceId == agenceId.Value);

        if (categorieId.HasValue)
            query = query.Where(a => a.CategorieId == categorieId.Value);

        return await query
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActiviteJour>> GetActivitesBySalarieAsync(
        int salarieId,
        Periode periode,
        CancellationToken cancellationToken = default)
    {
        return await _context.ActivitesJour
            .Where(a => a.SalarieId == salarieId
                        && a.DateTravail >= periode.DateFrom
                        && a.DateTravail <= periode.DateTo)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> AmbulancierExistsAsync(
        int salarieId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ActivitesJour
            .AnyAsync(a => a.SalarieId == salarieId, cancellationToken);
    }
}
