namespace CaSoft.StaffActivity.Domain.Entities;

public class Ambulancier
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
}
