using DemographCube.Application.DTOs;
using DemographCube.Application.Interfaces;
using DemographCube.Application.Services;
using DemographCube.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DemographicCube.Api.Tests.Services;

public sealed class MainServiceTests
{
    [Fact]
    public async Task ProcessPromptAsync_WhenModelNotFound_ReturnsFailure()
    {
        var findModel = new Mock<IFindModelService>();
        var generateQuery = new Mock<IGenerateQueryWithAIService>();
        var auditor = new Mock<IQueryAuditingService>();
        var executor = new Mock<IQueryExecutor>();

        findModel
            .Setup(x => x.FindModelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FindModelResponse { Success = false });

        var service = new MainService(
            findModel.Object,
            generateQuery.Object,
            auditor.Object,
            executor.Object,
            NullLogger<MainService>.Instance);

        var result = await service.ProcessPromptAsync("Alakasız bir soru örneği");

        Assert.False(result.Success);
        generateQuery.Verify(
            x => x.GenerateQueryDb(It.IsAny<FindModelResponse>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ProcessPromptAsync_WhenQueryIsUnsafe_ReturnsFailure()
    {
        var findModel = new Mock<IFindModelService>();
        var generateQuery = new Mock<IGenerateQueryWithAIService>();
        var auditor = new Mock<IQueryAuditingService>();
        var executor = new Mock<IQueryExecutor>();

        findModel
            .Setup(x => x.FindModelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FindModelResponse { Success = true, EntityType = EntityTypes.DimCity });

        generateQuery
            .Setup(x => x.GenerateQueryDb(It.IsAny<FindModelResponse>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("await _context.SaveChangesAsync()");

        auditor
            .Setup(x => x.CheckTheQuery(It.IsAny<string>()))
            .Returns((false, "Query is not safe"));

        var service = new MainService(
            findModel.Object,
            generateQuery.Object,
            auditor.Object,
            executor.Object,
            NullLogger<MainService>.Instance);

        var result = await service.ProcessPromptAsync("Tüm şehirleri getir lütfen");

        Assert.False(result.Success);
        Assert.Equal("Query is not safe", result.Message);
    }

    [Fact]
    public async Task ProcessPromptAsync_WhenAllStepsPass_ReturnsSafeQuery()
    {
        var findModel = new Mock<IFindModelService>();
        var generateQuery = new Mock<IGenerateQueryWithAIService>();
        var auditor = new Mock<IQueryAuditingService>();
        var executor = new Mock<IQueryExecutor>();

        const string expectedQuery = "await _context.DimCity.ToListAsync()";

        findModel
            .Setup(x => x.FindModelAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FindModelResponse { Success = true, EntityType = EntityTypes.DimCity });

        generateQuery
            .Setup(x => x.GenerateQueryDb(It.IsAny<FindModelResponse>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedQuery);

        auditor
            .Setup(x => x.CheckTheQuery(expectedQuery))
            .Returns((true, "Query is safe"));

        var service = new MainService(
            findModel.Object,
            generateQuery.Object,
            auditor.Object,
            executor.Object,
            NullLogger<MainService>.Instance);

        var result = await service.ProcessPromptAsync("Tüm şehirleri getir lütfen");

        Assert.True(result.Success);
        Assert.Equal(EntityTypes.DimCity, result.EntityType);
        Assert.Equal(expectedQuery, result.GeneratedQuery);
    }
}
