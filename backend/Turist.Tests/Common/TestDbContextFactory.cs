using Microsoft.EntityFrameworkCore;
using Turist.Data;

namespace Turist.Tests.Common;

/// <summary>
/// Crea contextos EF Core InMemory aislados para cada test.
/// </summary>
public static class TestDbContextFactory
{
    public static TuristDbContext Create()
    {
        var options = new DbContextOptionsBuilder<TuristDbContext>()
            .UseInMemoryDatabase($"turist-tests-{Guid.NewGuid()}")
            .Options;

        return new TuristDbContext(options);
    }
}
