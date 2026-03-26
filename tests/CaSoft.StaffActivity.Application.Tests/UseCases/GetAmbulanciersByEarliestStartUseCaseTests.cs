using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;
using Moq;
using FluentAssertions;

namespace CaSoft.StaffActivity.Application.Tests.UseCases;

public class GetAmbulanciersByEarliestStartUseCaseTests
{
    private readonly Mock<IActiviteRepository> _repositoryMock = new();
    private readonly GetAmbulanciersByEarliestStartUseCase _sut;

    public GetAmbulanciersByEarliestStartUseCaseTests()
    {
        _sut = new GetAmbulanciersByEarliestStartUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnAmbulanciersSortedByEarliestStart()
    {
        // Arrange
        var dateFrom = new DateOnly(2026, 3, 1);
        var dateTo = new DateOnly(2026, 3, 31);

        var activites = new List<ActiviteJour>
        {
            CreateActiviteWithStart(1, "Dupont Jean", new DateOnly(2026, 3, 2), new TimeOnly(6, 30)),
            CreateActiviteWithStart(1, "Dupont Jean", new DateOnly(2026, 3, 3), new TimeOnly(7, 0)),
            CreateActiviteWithStart(2, "Martin Paul", new DateOnly(2026, 3, 2), new TimeOnly(5, 45)),
        };

        _repositoryMock
            .Setup(r => r.GetActivitesByPeriodeAsync(It.IsAny<Periode>(), null, null, false, default))
            .ReturnsAsync(activites);

        // Act
        var result = await _sut.ExecuteAsync(dateFrom, dateTo);

        // Assert
        result.Items.Should().HaveCount(2);
        result.Items[0].NomComplet.Should().Be("Martin Paul");
        result.Items[0].HeureDebutLaPlusTot.Should().Be(new TimeOnly(5, 45));
        result.Items[1].NomComplet.Should().Be("Dupont Jean");
        result.Items[1].HeureDebutLaPlusTot.Should().Be(new TimeOnly(6, 30));
    }

    [Fact]
    public async Task Execute_WithTop_ShouldLimitResults()
    {
        // Arrange
        var dateFrom = new DateOnly(2026, 3, 1);
        var dateTo = new DateOnly(2026, 3, 31);

        var activites = new List<ActiviteJour>
        {
            CreateActiviteWithStart(1, "Dupont Jean", new DateOnly(2026, 3, 2), new TimeOnly(6, 30)),
            CreateActiviteWithStart(2, "Martin Paul", new DateOnly(2026, 3, 2), new TimeOnly(5, 45)),
            CreateActiviteWithStart(3, "Leroy Sophie", new DateOnly(2026, 3, 2), new TimeOnly(7, 15)),
        };

        _repositoryMock
            .Setup(r => r.GetActivitesByPeriodeAsync(It.IsAny<Periode>(), null, null, false, default))
            .ReturnsAsync(activites);

        // Act
        var result = await _sut.ExecuteAsync(dateFrom, dateTo, top: 2);

        // Assert
        result.Items.Should().HaveCount(2);
    }

    private static ActiviteJour CreateActiviteWithStart(int salarieId, string nom, DateOnly date, TimeOnly start) =>
        new()
        {
            SalarieId = salarieId,
            Matricule = $"MAT{salarieId:D4}",
            NomComplet = nom,
            Nom = nom.Split(' ')[0],
            Prenom = nom.Split(' ').Length > 1 ? nom.Split(' ')[1] : "",
            AgenceId = 1,
            AgenceNom = "Agence Principale",
            CategorieId = 1,
            CategorieNom = "Ambulancier",
            DateTravail = date,
            HeureDebut = start,
            HeureFin = start.AddHours(8),
            DureeHeures = 8m,
            NombreHeures = 8m,
            SemaineReference = "2026-W10",
            MoisReference = "2026-03",
            AnneeReference = 2026
        };
}
