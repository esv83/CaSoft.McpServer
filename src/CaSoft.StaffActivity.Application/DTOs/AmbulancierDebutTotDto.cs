namespace CaSoft.StaffActivity.Application.DTOs;

public record AmbulancierDebutTotDto
{
    public int SalarieId { get; init; }
    public string Matricule { get; init; } = string.Empty;
    public string NomComplet { get; init; } = string.Empty;
    public int AgenceId { get; init; }
    public string AgenceNom { get; init; } = string.Empty;
    public TimeOnly HeureDebutLaPlusTot { get; init; }
    public DateOnly DateObservation { get; init; }
    public int NombreJoursRetenus { get; init; }
}
