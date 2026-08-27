// B3.CdbCalculator.Tests/Services/CdbCalculationServiceTests.cs
using B3.CdbCalculator.Application.Services;

namespace B3.CdbCalculator.Tests.Services;

public class CdbCalculationServiceTests
{
    private readonly CdbCalculationService _service;

    public CdbCalculationServiceTests()
    {
        _service = new CdbCalculationService();
    }

    [Theory]
    [InlineData(1000, 6)]  // Bate na regra de <= 6 meses
    [InlineData(1000, 12)] // Bate na regra de <= 12 meses
    [InlineData(1000, 24)] // Bate na regra de <= 24 meses
    [InlineData(1000, 36)] // Bate na regra de > 24 meses
    public void Calculate_ShouldReturnCorrectValues_WhenInputIsValid(decimal initialValue, int months)
    {
        // Act
        var result = _service.Calculate(initialValue, months);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.GrossValue > initialValue, "O valor bruto deve ser maior que o inicial.");
        Assert.True(result.NetValue > initialValue, "O valor líquido deve ser maior que o inicial.");
        Assert.True(result.GrossValue > result.NetValue, "O valor bruto deve ser maior que o líquido após impostos.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Calculate_ShouldThrowArgumentException_WhenInitialValueIsInvalid(decimal invalidValue)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.Calculate(invalidValue, 6));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(-5)]
    public void Calculate_ShouldThrowArgumentException_WhenMonthsAreInvalid(int invalidMonths)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.Calculate(1000m, invalidMonths));
    }
}