namespace CaSoft.StaffActivity.Domain.Entities;

public class ActiviteJour
{
    public int SalarieId { get; init; }
    public string Matricule { get; init; } = string.Empty;
    public string Nom { get; init; } = string.Empty;
    public string Prenom { get; init; } = string.Empty;
    public string NomComplet { get; init; } = string.Empty;
    public int AgenceId { get; init; }
    public string AgenceNom { get; init; } = string.Empty;
    public int CategorieId { get; init; }
    public string CategorieNom { get; init; } = string.Empty;
    public DateOnly DateTravail { get; init; }
    public TimeOnly HeureDebut { get; init; }
    public TimeOnly HeureFin { get; init; }
    public decimal DureeHeures { get; init; }
    public decimal NombreHeures { get; init; }
    public string SemaineReference { get; init; } = string.Empty;
    public string MoisReference { get; init; } = string.Empty;
    public int AnneeReference { get; init; }
}
