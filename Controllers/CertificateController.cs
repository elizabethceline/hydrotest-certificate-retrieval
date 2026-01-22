using Microsoft.AspNetCore.Mvc;
using Hydrotest.Services;
using Hydrotest.Dtos;
using Hydrotest.Mappers;

namespace Hydrotest.Controllers;

[ApiController]
[Route("api")]
public class CertificatesController(GoogleSheetsService sheetsService) : ControllerBase
{
    private readonly GoogleSheetsService _sheetsService = sheetsService;

    [HttpGet("certificates")]
    public IActionResult GetCertificates()
    {
        try
        {
            var rows = _sheetsService.ReadRows();
            var result = rows.Select(CertificateMapper.MapRowToCertificate).ToList();
            return Ok(result);
        }
        catch (FormatException ex)
        {
            return BadRequest(new
            {
                error = new
                {
                    message = "Invalid format in spreadsheet",
                    details = ex.Message,
                    statusCode = 400
                }
            });
        }
    }

    [HttpGet("certificate/{serialNum}")]
    public IActionResult GetCertificateBySerialNum(string serialNum)
    {
        try
        {
            var rows = _sheetsService.ReadRows();
            var row = rows.FirstOrDefault(r => r.ElementAtOrDefault(0)?.ToString() == serialNum);

            if (row == null)
            {
                return NotFound(new
                {
                    error = new
                    {
                        message = "Certificate not found",
                        details = $"No certificate found with Serial Number: {serialNum}",
                        statusCode = 404
                    }
                });
            }

            return Ok(CertificateMapper.MapRowToCertificate(row));
        }
        catch (FormatException ex)
        {
            return BadRequest(new
            {
                error = new
                {
                    message = "Invalid format in spreadsheet",
                    details = ex.Message,
                    statusCode = 400
                }
            });
        }
    }
}