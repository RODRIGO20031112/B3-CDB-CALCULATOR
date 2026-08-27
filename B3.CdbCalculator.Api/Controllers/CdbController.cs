// B3.CdbCalculator.Api/Controllers/CdbController.cs
using B3.CdbCalculator.Api.ViewModels;
using B3.CdbCalculator.Application.Interfaces;
using B3.CdbCalculator.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace B3.CdbCalculator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CdbController(ICdbCalculationService service) : ControllerBase
{
    private readonly ICdbCalculationService _service = service;

    [HttpPost("calculate")]
    [ProducesResponseType(typeof(InvestmentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Calculate([FromBody] CdbCalculationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = _service.Calculate(request.InitialValue, request.Months, cancellationToken);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}