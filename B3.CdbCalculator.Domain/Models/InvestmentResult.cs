// B3.CdbCalculator.Domain/Models/InvestmentResult.cs
namespace B3.CdbCalculator.Domain.Models;

public class InvestmentResult(decimal grossValue, decimal netValue)
{
    public decimal GrossValue { get; } = grossValue;
    public decimal NetValue { get; } = netValue;
}