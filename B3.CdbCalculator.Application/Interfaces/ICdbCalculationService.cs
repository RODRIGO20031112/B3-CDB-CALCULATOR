// B3.CdbCalculator.Application/Interfaces/ICdbCalculationService.cs
using B3.CdbCalculator.Domain.Models;

namespace B3.CdbCalculator.Application.Interfaces;

public interface ICdbCalculationService
{
    InvestmentResult Calculate(decimal initialValue, int months, CancellationToken cancellationToken = default);
}