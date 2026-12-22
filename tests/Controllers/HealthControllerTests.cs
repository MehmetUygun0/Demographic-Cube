using DemographCube.Api.Controllers;
using DemographCube.Application.Interfaces;
using DemographCube.Application.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Moq;

namespace DemographicCube.Api.Tests.Controllers;

public sealed class HealthControllerTests
{
    [Fact]
    public async Task Get_WhenDatabaseConnectedAndAiConfigured_ReturnsOk()
    {
        var dbChecker = new Mock<IDatabaseHealthChecker>();
        dbChecker.Setup(x => x.CanConnectAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var options = Options.Create(new AiOptions { ApiKey = "test-key" });
        var controller = new HealthController(dbChecker.Object, options);

        var result = await controller.Get(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
    }

    [Fact]
    public async Task Get_WhenDatabaseConnectedAndAiMissing_ReturnsOk()
    {
        var dbChecker = new Mock<IDatabaseHealthChecker>();
        dbChecker.Setup(x => x.CanConnectAsync(It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var options = Options.Create(new AiOptions { ApiKey = string.Empty });
        var controller = new HealthController(dbChecker.Object, options);

        var result = await controller.Get(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(StatusCodes.Status200OK, okResult.StatusCode);
    }

    [Fact]
    public async Task Get_WhenDatabaseDisconnected_ReturnsServiceUnavailable()
    {
        var dbChecker = new Mock<IDatabaseHealthChecker>();
        dbChecker.Setup(x => x.CanConnectAsync(It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var options = Options.Create(new AiOptions { ApiKey = "test-key" });
        var controller = new HealthController(dbChecker.Object, options);

        var result = await controller.Get(CancellationToken.None);

        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, statusResult.StatusCode);
    }
}
