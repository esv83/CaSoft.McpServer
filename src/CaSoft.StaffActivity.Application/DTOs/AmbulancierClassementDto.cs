namespace CaSoft.StaffActivity.Application.DTOs;

public record AmbulancierClassementDto
{
    public int SalarieId { get; init; }
    public string Matricule { get; init; } = string.Empty;
    public string NomComplet { get; init; } = string.Empty;
    public int AgenceId { get; init; }
    public string AgenceNom { get; init; } = string.Empty;
    public decimal TotalHeures { get; init; }
    public decimal MoyenneHeures { get; init; }
    public int NombreJoursTravailles { get; init; }
    public int NombreSemainesConsiderees { get; init; }
    public TimeOnly? HeureDebutLaPlusTot { get; init; }
    public TimeOnly? HeureDebutMoyenne { get; init; }
}
