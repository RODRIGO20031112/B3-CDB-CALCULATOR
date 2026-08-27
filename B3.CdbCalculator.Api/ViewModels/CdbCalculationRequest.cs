// B3.CdbCalculator.Api/ViewModels/CdbCalculationRequest.cs
namespace B3.CdbCalculator.Api.ViewModels;

public class CdbCalculationRequest
{
    public decimal InitialValue { get; set; }
    public int Months { get; set; }
}