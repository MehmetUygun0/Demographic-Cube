using DemographCube.Infrastructure.Persistence;

namespace DemographicCube.Api.Tests.Services;

public sealed class QueryAuditingServiceTests
{
    private readonly QueryAuditingService _auditor = new();

    [Fact]
    public void CheckTheQuery_WhenReadOnlyLinqQueryIsValid_ReturnsSafe()
    {
        const string query = "await _context.DimCity.Where(x => x.CityKey > 0).ToListAsync()";

        var (success, message) = _auditor.CheckTheQuery(query);

        Assert.True(success);
        Assert.Equal("Query is safe", message);
    }

    [Fact]
    public void CheckTheQuery_WhenQueryIsEmpty_ReturnsNotSafe()
    {
        var (success, _) = _auditor.CheckTheQuery("   ");

        Assert.False(success);
    }

    [Fact]
    public void CheckTheQuery_WhenQueryUsesDisallowedMethod_ReturnsNotSafe()
    {
        const string query = "await _context.SaveChangesAsync()";

        var (success, _) = _auditor.CheckTheQuery(query);

        Assert.False(success);
    }

    [Fact]
    public void CheckTheQuery_WhenQueryUsesSystemCall_ReturnsNotSafe()
    {
        const string query = "System.IO.File.Delete(\"test.txt\")";

        var (success, _) = _auditor.CheckTheQuery(query);

        Assert.False(success);
    }
}
