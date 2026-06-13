using Microsoft.AspNetCore.Mvc;
using KDVCalculator.Models;
using KDVCalculator.Services;

namespace KDVCalculator.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KdvController : ControllerBase
{
    private readonly KdvCalculatorService _calculator;
    private readonly PdfExportService _pdfService;

    public KdvController(KdvCalculatorService calculator, PdfExportService pdfService)
    {
        _calculator = calculator;
        _pdfService = pdfService;
    }

    [HttpPost("calculate")]
    public ActionResult<KdvDeclaration> Calculate([FromBody] KdvDeclaration declaration)
    {
        try
        {
            var result = _calculator.Calculate(declaration);
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("export-pdf")]
    public IActionResult ExportPdf([FromBody] KdvDeclaration declaration)
    {
        var result = _calculator.Calculate(declaration);
        var pdfBytes = _pdfService.GeneratePdf(result);
        return File(pdfBytes, "application/pdf", $"KDV_Beyanname_{DateTime.Now:yyyyMMdd}.pdf");
    }
}