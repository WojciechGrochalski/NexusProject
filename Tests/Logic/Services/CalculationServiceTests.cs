using FluentAssertions;
using FluentAssertions.Common;
using Moq;
using NexusProject.Logic.Consts;
using NexusProject.Logic.Dto;
using NexusProject.Repo.Services;

namespace Tests.Logic.Services;

public class CalculationServiceTests
{
    private readonly CalculationService _calculationService;

    private static CurrencyDto CreateCurrencyDto(string code, decimal askRate, DateOnly date)
    {
        return new CurrencyDto
        {
            Code = code,
            Rates =
            [
                new RateDto { Ask = askRate, EffectiveDate = date.ToDateTime(TimeOnly.MinValue) }
            ]
        };
    }

    private readonly DateOnly TestDate = DateOnly.FromDateTime(DateTime.Today);


    public CalculationServiceTests()
    {
        _calculationService = new CalculationService();
    }

    [Fact]
    public void CalculateTable_ShouldCallTwoCurrencyMethod_WhenBothCurrenciesAreProvided()
    {
        // Arrange
        var source = CreateCurrencyDto("EUR", 4.50m, TestDate);
        var target = CreateCurrencyDto("USD", 4.00m, TestDate);
        // 4.50 / 4.00 = 1.1250

        // Act
        CalculateDataDto result = _calculationService.CalculateTable(source, target);

        // Assert
        result.Should().NotBeNull();
        result.Table.Should().HaveCount(1);
        result.Table.First().CrossRate.Should().Be(1.1250m);
        result.MaxAskValue.Should().Be(4.5000m);
    }

    [Fact]
    public void CalculateTable_ShouldCallPlnMethod_WhenSourceCurrencyIsNull()
    {
        // Arrange (PLN -> X)
        var source = (CurrencyDto?)null; // PLN
        var target = CreateCurrencyDto("USD", 4.00m, TestDate);
        // 1.00 / 4.00 = 0.2500

        // Act
        CalculateDataDto result = _calculationService.CalculateTable(source, target);

        // Assert 
        result.Should().NotBeNull();
        result.Table.Should().HaveCount(1);
        result.Table.First().CodeA.Should().Be(ConstValues.NbpPln);
        result.Table.First().CodeB.Should().Be("USD");
        result.Table.First().CrossRate.Should().Be(0.2500m);

        // (PLN->X): MaxAskValue = 1 / MinRate (1 / 4.00 = 0.2500)
        result.MaxAskValue.Should().Be(0.2500m);
    }

    [Fact]
    public void CalculateTable_ShouldCallPlnMethod_WhenTargetCurrencyIsNull()
    {
        // Arrange (X -> PLN)
        var source = CreateCurrencyDto("EUR", 4.50m, TestDate);
        var target = (CurrencyDto?)null; // PLN
        // 4.50 / 1.00 = 4.5000

        // Act
        CalculateDataDto result = _calculationService.CalculateTable(source, target);

        // Assert
        result.Should().NotBeNull();
        result.Table.Should().HaveCount(1);
        result.Table.First().CodeA.Should().Be("EUR");
        result.Table.First().CodeB.Should().Be(ConstValues.NbpPln);
        result.Table.First().CrossRate.Should().Be(4.5000m);

        // (X->PLN): MaxAskValue = MaxRate (czyli 4.5000)
        result.MaxAskValue.Should().Be(4.5000m);
    }


    [Theory]
    [Trait("Category", "Success")]
    [InlineData(1.2500, 0.8333, 1.5001)] // 1.2500 / 0.8333 ≈ 1.50006 -> 1.5001
    [InlineData(10.0, 3.0, 3.3333)]     // 10 / 3 ≈ 3.333333 -> 3.3333
    [InlineData(0.5000, 2.0000, 0.2500)] // 0.5 / 2.0 = 0.2500
    [InlineData(1.5000, 1.5000, 1.0000)] // 1.5 / 1.5 = 1.0000

    public void CalculateCrossRate_ShouldReturnCorrectRate_WhenValidInputs(
            decimal sourceAskPrice,
            decimal targetAskPrice,
            decimal expectedRate)
    {
        // Act
        decimal result = _calculationService.CalculateCrossRate(sourceAskPrice, targetAskPrice);

        // Assert
        result.Should().Be(expectedRate,
            $"Result for values {sourceAskPrice} / {targetAskPrice} should be {expectedRate}.");
    }

    [Theory]
    [Trait("Category", "Failure")]
    [InlineData(0.0, 1.5000, 0.0)]
    [InlineData(1.2000, 0.0, 0.0)]
    [InlineData(0.0, 0.0, 0.0)]
    [InlineData(1.0, 0.00000001, 100000000.0000)]
    [InlineData(1.0, -2.0, -0.5000)]

    public void CalculateCrossRate_ShouldReturnZeroOrValidResult_WhenInputsAreEdgeCases(
         decimal sourceAskPrice,
         decimal targetAskPrice,
         decimal expectedRate)
    {
        // Act
        decimal result = _calculationService.CalculateCrossRate(sourceAskPrice, targetAskPrice);

        // Assert
        result.Should().Be(expectedRate,
            $"Result in edge cases ({sourceAskPrice} / {targetAskPrice}) should be {expectedRate}.");
    }
}
