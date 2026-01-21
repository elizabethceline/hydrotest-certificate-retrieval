using Microsoft.AspNetCore.Mvc;
using Hydrotest.Services;
using Hydrotest.Dtos;

namespace Hydrotest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CertificatesController(GoogleSheetsService sheetsService) : ControllerBase
{
    private readonly GoogleSheetsService _sheetsService = sheetsService;

    [HttpGet]
    public IActionResult GetCertificates()
    {
        var rows = _sheetsService.ReadRows();

        var result = rows.Select(r => new CertificateDto
        {
            SerialNum = r.ElementAtOrDefault(0)?.ToString() ?? "",
            LastTestDate = DateTime.Parse(r.ElementAtOrDefault(1)?.ToString() ?? ""),
            NextDate = DateTime.Parse(r.ElementAtOrDefault(2)?.ToString() ?? ""),
            CertificateNumber = r.ElementAtOrDefault(3)?.ToString() ?? "",
            CertificateFile = r.ElementAtOrDefault(4)?.ToString() ?? ""
        });

        return Ok(result);
    }

    // get certificate by id
    [HttpGet("{id}")]
    public IActionResult GetCertificateById(string id)
    {
        var rows = _sheetsService.ReadRows();
        var row = rows.FirstOrDefault(r => r.ElementAtOrDefault(0)?.ToString() == id);
        if (row == null)
        {
            return NotFound();
        }
        var certificate = new CertificateDto
        {
            SerialNum = row.ElementAtOrDefault(0)?.ToString() ?? "",
            LastTestDate = DateTime.Parse(row.ElementAtOrDefault(1)?.ToString() ?? ""),
            NextDate = DateTime.Parse(row.ElementAtOrDefault(2)?.ToString() ?? ""),
            CertificateNumber = row.ElementAtOrDefault(3)?.ToString() ?? "",
            CertificateFile = row.ElementAtOrDefault(4)?.ToString() ?? ""
        };
        return Ok(certificate);
    }
}
