namespace CaSoft.StaffActivity.Application.DTOs;

public record AmbulancierMoyenneDto
{
    public int SalarieId { get; init; }
    public string NomComplet { get; init; } = string.Empty;
    public DateOnly DateDebut { get; init; }
    public DateOnly DateFin { get; init; }
    public string UniteMoyenne { get; init; } = string.Empty;
    public decimal TotalHeures { get; init; }
    public decimal ValeurMoyenne { get; init; }
    public int NombreUnites { get; init; }
}
