// B3.CdbCalculator.Tests/Domain/CdbCalculatorRuleTests.cs
using B3.CdbCalculator.Domain.Entities.Rules;

namespace B3.CdbCalculator.Tests.Domain;

public class CdbCalculatorRuleTests
{
    [Theory]
    [InlineData(1000, 6, 1059.76)]  
    [InlineData(1000, 12, 1123.08)] 
    public void Calculate_ShouldReturnExpectedGrossValue_WhenMonthsAreApplied(decimal initialValue, int months, decimal expectedGross)
    {
        // Act
        var result = CdbCalculatorRule.Calculate(initialValue, months);

        // Assert 
        Assert.Equal(expectedGross, result.GrossValue);
    }

    [Theory]
    [InlineData(1000, 6, 0.225)]   
    [InlineData(1000, 7, 0.20)]    
    [InlineData(1000, 12, 0.20)]   
    [InlineData(1000, 13, 0.175)]  
    [InlineData(1000, 24, 0.175)]  
    [InlineData(1000, 25, 0.15)]   
    [InlineData(1000, 36, 0.15)]   
    public void Calculate_ShouldApplyCorrectTaxRate_BasedOnMonths(decimal initialValue, int months, decimal expectedTaxRate)
    {
        // Act
        var result = CdbCalculatorRule.Calculate(initialValue, months);

        decimal unroundedGross = initialValue;
        for (int i = 0; i < months; i++)
        {
            unroundedGross *= 1 + (0.009m * 1.08m);
        }

        var profit = unroundedGross - initialValue;
        var expectedTaxAmount = profit * expectedTaxRate;
        var expectedNet = unroundedGross - expectedTaxAmount;

        // Assert
        Assert.Equal(decimal.Round(expectedNet, 2), result.NetValue);
    }
}