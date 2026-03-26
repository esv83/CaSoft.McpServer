using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;
using Moq;
using FluentAssertions;

namespace CaSoft.StaffActivity.Application.Tests.UseCases;

public class GetAmbulancierAverageHoursUseCaseTests
{
    private readonly Mock<IActiviteRepository> _repositoryMock = new();
    private readonly GetAmbulancierAverageHoursUseCase _sut;

    public GetAmbulancierAverageHoursUseCaseTests()
    {
        _sut = new GetAmbulancierAverageHoursUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task Execute_GroupByDay_ShouldReturnCorrectAverage()
    {
        // Arrange
        var ambulancierId = 1;
        var dateFrom = new DateOnly(2026, 3, 1);
        var dateTo = new DateOnly(2026, 3, 31);

        _repositoryMock.Setup(r => r.AmbulancierExistsAsync(ambulancierId, default)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.GetActivitesBySalarieAsync(ambulancierId, It.IsAny<Periode>(), default))
            .ReturnsAsync(new List<ActiviteJour>
            {
                CreateActivite(1, "Dupont Jean", new DateOnly(2026, 3, 2), 8m, "2026-W10", "2026-03"),
                CreateActivite(1, "Dupont Jean", new DateOnly(2026, 3, 3), 10m, "2026-W10", "2026-03"),
                CreateActivite(1, "Dupont Jean", new DateOnly(2026, 3, 9), 9m, "2026-W11", "2026-03"),
            });

        // Act
        var result = await _sut.ExecuteAsync(ambulancierId, dateFrom, dateTo, GroupBy.Day);

        // Assert
        result.TotalHeures.Should().Be(27m);
        result.NombreUnites.Should().Be(3);
        result.ValeurMoyenne.Should().Be(9m);
        result.UniteMoyenne.Should().Be("day");
    }

    [Fact]
    public async Task Execute_GroupByWeek_ShouldReturnCorrectAverage()
    {
        // Arrange
        var ambulancierId = 1;
        var dateFrom = new DateOnly(2026, 3, 1);
        var dateTo = new DateOnly(2026, 3, 31);

        _repositoryMock.Setup(r => r.AmbulancierExistsAsync(ambulancierId, default)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.GetActivitesBySalarieAsync(ambulancierId, It.IsAny<Periode>(), default))
            .ReturnsAsync(new List<ActiviteJour>
            {
                CreateActivite(1, "Dupont Jean", new DateOnly(2026, 3, 2), 8m, "2026-W10", "2026-03"),
                CreateActivite(1, "Dupont Jean", new DateOnly(2026, 3, 3), 10m, "2026-W10", "2026-03"),
                CreateActivite(1, "Dupont Jean", new DateOnly(2026, 3, 9), 9m, "2026-W11", "2026-03"),
            });

        // Act
        var result = await _sut.ExecuteAsync(ambulancierId, dateFrom, dateTo, GroupBy.Week);

        // Assert
        result.TotalHeures.Should().Be(27m);
        result.NombreUnites.Should().Be(2);
        result.ValeurMoyenne.Should().Be(13.5m);
        result.UniteMoyenne.Should().Be("week");
    }

    [Fact]
    public async Task Execute_AmbulancierNotFound_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AmbulancierExistsAsync(999, default)).ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _sut.ExecuteAsync(999, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), GroupBy.Day));
    }

    [Fact]
    public async Task Execute_NoData_ShouldReturnZeroAverage()
    {
        // Arrange
        _repositoryMock.Setup(r => r.AmbulancierExistsAsync(1, default)).ReturnsAsync(true);
        _repositoryMock.Setup(r => r.GetActivitesBySalarieAsync(1, It.IsAny<Periode>(), default))
            .ReturnsAsync(new List<ActiviteJour>());

        // Act
        var result = await _sut.ExecuteAsync(1, new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31), GroupBy.Day);

        // Assert
        result.TotalHeures.Should().Be(0);
        result.ValeurMoyenne.Should().Be(0);
        result.NombreUnites.Should().Be(0);
    }

    private static ActiviteJour CreateActivite(int salarieId, string nom, DateOnly date, decimal heures, string semaine, string mois) =>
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
            HeureDebut = new TimeOnly(7, 0),
            HeureFin = new TimeOnly(15, 0),
            DureeHeures = heures,
            NombreHeures = heures,
            SemaineReference = semaine,
            MoisReference = mois,
            AnneeReference = date.Year
        };
}
