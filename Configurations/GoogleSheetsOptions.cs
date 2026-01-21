namespace Hydrotest.Configurations
{
    public class GoogleSheetsOptions
    {
        public string ApplicationName { get; set; } = string.Empty;
        public string SpreadsheetId { get; set; } = string.Empty;
        public string CredentialsPath { get; set; } = string.Empty;
        public string CertificateSheets { get; set; } = string.Empty;
    }
}