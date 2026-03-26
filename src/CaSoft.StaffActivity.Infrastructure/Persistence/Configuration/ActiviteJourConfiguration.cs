using CaSoft.StaffActivity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CaSoft.StaffActivity.Infrastructure.Persistence.Configuration;

public class ActiviteJourConfiguration : IEntityTypeConfiguration<ActiviteJour>
{
    public void Configure(EntityTypeBuilder<ActiviteJour> builder)
    {
        builder.ToView("vw_AmbulancierActiviteJour");
        builder.HasNoKey();

        builder.Property(a => a.SalarieId).HasColumnName("SalarieId");
        builder.Property(a => a.Matricule).HasColumnName("Matricule").HasMaxLength(50);
        builder.Property(a => a.Nom).HasColumnName("Nom").HasMaxLength(100);
        builder.Property(a => a.Prenom).HasColumnName("Prenom").HasMaxLength(100);
        builder.Property(a => a.NomComplet).HasColumnName("NomComplet").HasMaxLength(200);
        builder.Property(a => a.AgenceId).HasColumnName("AgenceId");
        builder.Property(a => a.AgenceNom).HasColumnName("AgenceNom").HasMaxLength(200);
        builder.Property(a => a.CategorieId).HasColumnName("CategorieId");
        builder.Property(a => a.CategorieNom).HasColumnName("CategorieNom").HasMaxLength(200);
        builder.Property(a => a.DateTravail).HasColumnName("DateTravail");
        builder.Property(a => a.HeureDebut).HasColumnName("HeureDebut");
        builder.Property(a => a.HeureFin).HasColumnName("HeureFin");
        builder.Property(a => a.DureeHeures).HasColumnName("DureeHeures").HasColumnType("decimal(10,2)");
        builder.Property(a => a.NombreHeures).HasColumnName("NombreHeures").HasColumnType("decimal(10,2)");
        builder.Property(a => a.SemaineReference).HasColumnName("SemaineReference").HasMaxLength(20);
        builder.Property(a => a.MoisReference).HasColumnName("MoisReference").HasMaxLength(20);
        builder.Property(a => a.AnneeReference).HasColumnName("AnneeReference");
    }
}
