using Hydrotest.Dtos;

namespace Hydrotest.Mappers;

public static class CertificateMapper
{
    public static CertificateDto MapRowToCertificate(IList<object> row)
    {
        var lastTestDateStr = row.ElementAtOrDefault(1)?.ToString();
        var nextDateStr = row.ElementAtOrDefault(2)?.ToString();

        return new CertificateDto
        {
            SerialNum = row.ElementAtOrDefault(0)?.ToString() ?? "",
            LastTestDate = !string.IsNullOrWhiteSpace(lastTestDateStr) ? DateTime.Parse(lastTestDateStr) : null,
            NextDate = !string.IsNullOrWhiteSpace(nextDateStr) ? DateTime.Parse(nextDateStr) : null,
            CertificateNumber = row.ElementAtOrDefault(3)?.ToString() ?? "",
            CertificateFile = row.ElementAtOrDefault(4)?.ToString() ?? ""
        };
    }
}