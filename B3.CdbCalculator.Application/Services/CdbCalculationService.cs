// B3.CdbCalculator.Application/Services/CdbCalculationService.cs
using B3.CdbCalculator.Application.Interfaces;
using B3.CdbCalculator.Domain.Entities.Rules;
using B3.CdbCalculator.Domain.Models;

namespace B3.CdbCalculator.Application.Services;

public class CdbCalculationService : ICdbCalculationService
{
    public InvestmentResult Calculate(decimal initialValue, int months, CancellationToken cancellationToken = default)
    {
        if (initialValue <= 0)
        {
            throw new ArgumentException("O valor inicial deve ser maior que zero.", nameof(initialValue));
        }

        if (months <= 1)
        {
            throw new ArgumentException("O prazo de resgate deve ser maior que 1 mês.", nameof(months));
        }

        cancellationToken.ThrowIfCancellationRequested();

        return CdbCalculatorRule.Calculate(initialValue, months);
    }
}