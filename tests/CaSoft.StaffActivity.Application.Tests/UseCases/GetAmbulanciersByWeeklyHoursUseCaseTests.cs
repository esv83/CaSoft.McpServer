using CaSoft.StaffActivity.Application.UseCases;
using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.Ports;
using CaSoft.StaffActivity.Domain.ValueObjects;
using Moq;
using FluentAssertions;

namespace CaSoft.StaffActivity.Application.Tests.UseCases;

public class GetAmbulanciersByWeeklyHoursUseCaseTests
{
    private readonly Mock<IActiviteRepository> _repositoryMock = new();
    private readonly GetAmbulanciersByWeeklyHoursUseCase _sut;

    public GetAmbulanciersByWeeklyHoursUseCaseTests()
    {
        _sut = new GetAmbulanciersByWeeklyHoursUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task Execute_ShouldReturnAmbulanciersSortedByTotalHoursDescending()
    {
        // Arrange
        var weekStart = new DateOnly(2026, 3, 16);
        var weekEnd = new DateOnly(2026, 3, 22);

        var activites = new List<ActiviteJour>
        {
            CreateActivite(1, "Dupont Jean", weekStart, 8m),
            CreateActivite(1, "Dupont Jean", weekStart.AddDays(1), 10m),
            CreateActivite(2, "Martin Paul", weekStart, 12m),
        };

        _repositoryMock
            .Setup(r => r.GetActivitesByPeriodeAsync(
                It.IsAny<Periode>(), null, null, false, default))
            .ReturnsAsync(activites);

        // Act
        var result = await _sut.ExecuteAsync(weekStart, weekEnd);

        // Assert
        result.Items.Should().HaveCount(2);
        result.Items[0].NomComplet.Should().Be("Dupont Jean");
        result.Items[0].TotalHeures.Should().Be(18m);
        result.Items[1].NomComplet.Should().Be("Martin Paul");
        result.Items[1].TotalHeures.Should().Be(12m);
    }

    [Fact]
    public async Task Execute_ShouldSortByNameWhenHoursAreEqual()
    {
        // Arrange
        var weekStart = new DateOnly(2026, 3, 16);
        var weekEnd = new DateOnly(2026, 3, 22);

        var activites = new List<ActiviteJour>
        {
            CreateActivite(1, "Dupont Jean", weekStart, 10m),
            CreateActivite(2, "Albert Marie", weekStart, 10m),
        };

        _repositoryMock
            .Setup(r => r.GetActivitesByPeriodeAsync(
                It.IsAny<Periode>(), null, null, false, default))
            .ReturnsAsync(activites);

        // Act
        var result = await _sut.ExecuteAsync(weekStart, weekEnd);

        // Assert
        result.Items[0].NomComplet.Should().Be("Albert Marie");
        result.Items[1].NomComplet.Should().Be("Dupont Jean");
    }

    [Fact]
    public async Task Execute_ShouldReturnEmptyWhenNoData()
    {
        // Arrange
        var weekStart = new DateOnly(2026, 3, 16);
        var weekEnd = new DateOnly(2026, 3, 22);

        _repositoryMock
            .Setup(r => r.GetActivitesByPeriodeAsync(
                It.IsAny<Periode>(), null, null, false, default))
            .ReturnsAsync(new List<ActiviteJour>());

        // Act
        var result = await _sut.ExecuteAsync(weekStart, weekEnd);

        // Assert
        result.Items.Should().BeEmpty();
        result.ItemCount.Should().Be(0);
    }

    [Fact]
    public async Task Execute_WithInvalidPeriod_ShouldThrowArgumentException()
    {
        // Arrange
        var weekStart = new DateOnly(2026, 3, 22);
        var weekEnd = new DateOnly(2026, 3, 16);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => _sut.ExecuteAsync(weekStart, weekEnd));
    }

    private static ActiviteJour CreateActivite(int salarieId, string nom, DateOnly date, decimal heures) =>
        new()
        {
            SalarieId = salarieId,
            Matricule = $"MAT{salarieId:D4}",
            Nom = nom.Split(' ')[0],
            Prenom = nom.Split(' ').Length > 1 ? nom.Split(' ')[1] : "",
            NomComplet = nom,
            AgenceId = 1,
            AgenceNom = "Agence Principale",
            CategorieId = 1,
            CategorieNom = "Ambulancier",
            DateTravail = date,
            HeureDebut = new TimeOnly(7, 0),
            HeureFin = new TimeOnly(15, 0),
            DureeHeures = heures,
            NombreHeures = heures,
            SemaineReference = "2026-W12",
            MoisReference = "2026-03",
            AnneeReference = 2026
        };
}
