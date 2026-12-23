using DemographCube.Application.DTOs;
using DemographCube.Application.Validators;

namespace DemographicCube.Api.Tests.Validators;

public sealed class PromptRequestValidatorTests
{
    private readonly PromptRequestValidator _validator = new();

    [Fact]
    public void Validate_WhenPromptIsEmpty_ShouldFail()
    {
        var result = _validator.Validate(new PromptRequest { Prompt = "" });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WhenPromptIsTooShort_ShouldFail()
    {
        var result = _validator.Validate(new PromptRequest { Prompt = "a b" });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WhenPromptHasFewerThanThreeWords_ShouldFail()
    {
        var result = _validator.Validate(new PromptRequest { Prompt = "İstanbul nüfusu" });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WhenPromptIsValid_ShouldSucceed()
    {
        var result = _validator.Validate(new PromptRequest { Prompt = "İllere göre yaş ortalaması nedir?" });

        Assert.True(result.IsValid);
    }
}
