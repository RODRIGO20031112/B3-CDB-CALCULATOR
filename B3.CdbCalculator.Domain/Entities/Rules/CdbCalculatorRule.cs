// B3.CdbCalculator.Domain/Entities/Rules/CdbCalculatorRule.cs
using B3.CdbCalculator.Domain.Models;

namespace B3.CdbCalculator.Domain.Entities.Rules;

public static class CdbCalculatorRule
{
    private const decimal CdiRate = 0.009m;
    private const decimal TbRate = 1.08m;

    public static InvestmentResult Calculate(decimal initialValue, int months)
    {
        decimal finalValue = initialValue;

        for (int i = 0; i < months; i++)
        {
            finalValue *= 1 + (CdiRate * TbRate);
        }

        decimal profit = finalValue - initialValue;

        decimal taxRate = TaxRule.GetTaxRateByMonths(months);
        decimal taxAmount = profit * taxRate;

        decimal netValue = finalValue - taxAmount;

        return new InvestmentResult(
            grossValue: decimal.Round(finalValue, 2), 
            netValue: decimal.Round(netValue, 2)
        );
    }
}