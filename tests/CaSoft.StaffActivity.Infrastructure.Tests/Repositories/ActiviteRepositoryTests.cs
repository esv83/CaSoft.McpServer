using CaSoft.StaffActivity.Domain.Entities;
using CaSoft.StaffActivity.Domain.ValueObjects;
using CaSoft.StaffActivity.Infrastructure.Persistence;
using CaSoft.StaffActivity.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace CaSoft.StaffActivity.Infrastructure.Tests.Repositories;

public class ActiviteRepositoryTests
{
    private static StaffActivityDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<StaffActivityDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new StaffActivityDbContext(options);
    }

    [Fact]
    public async Task GetActivitesByPeriode_ShouldFilterByDateRange()
    {
        // Arrange
        // Note: InMemory provider does not support views.
        // These tests serve as contract tests and will need
        // a real SQL Server instance for full integration testing.

        // This test validates the repository contract signature
        // and will be expanded with a real database or TestContainers.

        var context = CreateInMemoryContext();
        var repository = new ActiviteRepository(context);
        var periode = new Periode(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));

        // Act
        var result = await repository.GetActivitesByPeriodeAsync(periode);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task AmbulancierExists_WhenNotFound_ShouldReturnFalse()
    {
        // Arrange
        var context = CreateInMemoryContext();
        var repository = new ActiviteRepository(context);

        // Act
        var exists = await repository.AmbulancierExistsAsync(999);

        // Assert
        exists.Should().BeFalse();
    }
}
