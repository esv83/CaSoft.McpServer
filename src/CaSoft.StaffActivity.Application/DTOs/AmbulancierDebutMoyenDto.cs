namespace CaSoft.StaffActivity.Application.DTOs;

public record AmbulancierDebutMoyenDto
{
    public int SalarieId { get; init; }
    public string Matricule { get; init; } = string.Empty;
    public string NomComplet { get; init; } = string.Empty;
    public int AgenceId { get; init; }
    public string AgenceNom { get; init; } = string.Empty;
    public TimeOnly HeureDebutMoyenne { get; init; }
    public int NombreJoursRetenus { get; init; }
    public TimeOnly HeureMinimaleObservee { get; init; }
    public TimeOnly HeureMaximaleObservee { get; init; }
}
