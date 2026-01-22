namespace Hydrotest.Dtos
{
    public class CertificateDto
    {
        public string SerialNum { get; set; } = string.Empty;
        public DateTime? LastTestDate { get; set; }
        public DateTime? NextDate { get; set; }
        public string CertificateNumber { get; set; } = string.Empty;
        public string CertificateFile { get; set; } = string.Empty;
    }
}