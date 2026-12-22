using DemographCube.Api.ExceptionHandling;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DemographicCube.Api.Tests.ExceptionHandling;

public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_ValidationException_Returns400BadRequest()
    {
        ProblemDetailsContext? captured = null;
        var problemDetailsService = new Mock<IProblemDetailsService>();
        problemDetailsService
            .Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(ctx => captured = ctx)
            .ReturnsAsync(true);

        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(e => e.EnvironmentName).Returns(Environments.Production);

        var handler = new GlobalExceptionHandler(
            problemDetailsService.Object,
            environment.Object,
            NullLogger<GlobalExceptionHandler>.Instance);

        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/prompt";
        var exception = new ValidationException([new ValidationFailure("Prompt", "Soru boş olamaz.")]);

        var handled = await handler.TryHandleAsync(httpContext, exception, CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status400BadRequest, httpContext.Response.StatusCode);
        Assert.NotNull(captured);
        Assert.Equal("Doğrulama hatası.", captured!.ProblemDetails.Title);
    }

    [Fact]
    public async Task TryHandleAsync_HttpRequestException_Returns502BadGateway()
    {
        var problemDetailsService = new Mock<IProblemDetailsService>();
        problemDetailsService.Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>())).ReturnsAsync(true);

        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(e => e.EnvironmentName).Returns(Environments.Production);

        var handler = new GlobalExceptionHandler(
            problemDetailsService.Object,
            environment.Object,
            NullLogger<GlobalExceptionHandler>.Instance);

        var httpContext = new DefaultHttpContext();

        var handled = await handler.TryHandleAsync(httpContext, new HttpRequestException("AI kapalı"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status502BadGateway, httpContext.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_TimeoutException_Returns504GatewayTimeout()
    {
        var problemDetailsService = new Mock<IProblemDetailsService>();
        problemDetailsService.Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>())).ReturnsAsync(true);

        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(e => e.EnvironmentName).Returns(Environments.Production);

        var handler = new GlobalExceptionHandler(
            problemDetailsService.Object,
            environment.Object,
            NullLogger<GlobalExceptionHandler>.Instance);

        var httpContext = new DefaultHttpContext();

        var handled = await handler.TryHandleAsync(httpContext, new TimeoutException(), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status504GatewayTimeout, httpContext.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_GenericExceptionInProduction_HidesDetailAndReturns500()
    {
        ProblemDetailsContext? captured = null;
        var problemDetailsService = new Mock<IProblemDetailsService>();
        problemDetailsService
            .Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(ctx => captured = ctx)
            .ReturnsAsync(true);

        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(e => e.EnvironmentName).Returns(Environments.Production);

        var handler = new GlobalExceptionHandler(
            problemDetailsService.Object,
            environment.Object,
            NullLogger<GlobalExceptionHandler>.Instance);

        var httpContext = new DefaultHttpContext();

        var handled = await handler.TryHandleAsync(httpContext, new Exception("Gizli iç hata"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, httpContext.Response.StatusCode);
        Assert.NotNull(captured);
        Assert.Equal("Beklenmeyen bir hata oluştu.", captured!.ProblemDetails.Detail);
    }
}
