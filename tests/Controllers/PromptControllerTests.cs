using DemographCube.Api.Controllers;
using DemographCube.Application.DTOs;
using DemographCube.Application.Interfaces;
using DemographCube.Domain.Enums;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DemographicCube.Api.Tests.Controllers;

public sealed class PromptControllerTests
{
    [Fact]
    public async Task Post_WhenPromptSucceeds_RunsQueryAndReturnsData()
    {
        var mainService = new Mock<IMainService>();
        var validator = new Mock<IValidator<PromptRequest>>();

        validator
            .Setup(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        mainService
            .Setup(s => s.ProcessPromptAsync("Ankara nüfus verisi nedir?", It.IsAny<CancellationToken>(), null))
            .ReturnsAsync(new PromptResponse
            {
                Success = true,
                EntityType = EntityTypes.CubeCityAgeSummary,
                GeneratedQuery = "db.CubeCityAgeSummaries.ToList()"
            });

        var expectedData = new List<object> { new { City = "Ankara", Total = 100 } };
        mainService
            .Setup(s => s.RunTheQueryAsync<object>("db.CubeCityAgeSummaries.ToList()", It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedData);

        var controller = new PromptController(mainService.Object, validator.Object, NullLogger<PromptController>.Instance);

        var result = await controller.Post(new PromptRequest { Prompt = "  Ankara nüfus verisi nedir?  " }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PromptResponse>(ok.Value);
        Assert.True(payload.Success);
        Assert.Same(expectedData, payload.Data);
    }

    [Fact]
    public async Task Post_WhenProcessPromptFails_DoesNotExecuteQuery()
    {
        var mainService = new Mock<IMainService>();
        var validator = new Mock<IValidator<PromptRequest>>();

        validator
            .Setup(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        mainService
            .Setup(s => s.ProcessPromptAsync(It.IsAny<string>(), It.IsAny<CancellationToken>(), null))
            .ReturnsAsync(new PromptResponse
            {
                Success = false,
                Message = "Uygun veri kümesi bulunamadı."
            });

        var controller = new PromptController(mainService.Object, validator.Object, NullLogger<PromptController>.Instance);

        var result = await controller.Post(new PromptRequest { Prompt = "Geçersiz bir soru örneği" }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PromptResponse>(ok.Value);
        Assert.False(payload.Success);
        mainService.Verify(s => s.RunTheQueryAsync<object>(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Post_WhenQueryExecutionThrows_ReturnsFailureResponse()
    {
        var mainService = new Mock<IMainService>();
        var validator = new Mock<IValidator<PromptRequest>>();

        validator
            .Setup(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        mainService
            .Setup(s => s.ProcessPromptAsync(It.IsAny<string>(), It.IsAny<CancellationToken>(), null))
            .ReturnsAsync(new PromptResponse
            {
                Success = true,
                EntityType = EntityTypes.DimCity,
                GeneratedQuery = "db.DimCities.ToList()"
            });

        mainService
            .Setup(s => s.RunTheQueryAsync<object>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Sorgu hatası"));

        var controller = new PromptController(mainService.Object, validator.Object, NullLogger<PromptController>.Instance);

        var result = await controller.Post(new PromptRequest { Prompt = "Şehir listesini getir lütfen" }, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsType<PromptResponse>(ok.Value);
        Assert.False(payload.Success);
        Assert.Equal("SQL sorgusu üretilemedi veya çalıştırılamadı.", payload.Message);
    }
}
