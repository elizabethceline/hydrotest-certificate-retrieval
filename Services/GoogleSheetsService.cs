using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Microsoft.Extensions.Options;
using Hydrotest.Configurations;

namespace Hydrotest.Services;

public class GoogleSheetsService
{
    private readonly SheetsService _sheetsService;
    private readonly GoogleSheetsOptions _options;

    public GoogleSheetsService(IOptions<GoogleSheetsOptions> options)
    {
        _options = options.Value;

        try
        {
            GoogleCredential credential;
            using (var stream = new FileStream(_options.CredentialsPath, FileMode.Open, FileAccess.Read))
            {
                // authenticate using service account
                var serviceAccountCredential = ServiceAccountCredential.FromServiceAccountData(stream);
                credential = serviceAccountCredential.ToGoogleCredential()
                    .CreateScoped(SheetsService.Scope.SpreadsheetsReadonly);
            }

            _sheetsService = new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = _options.ApplicationName
            });
        }
        catch (FileNotFoundException ex)
        {
            throw new InvalidOperationException($"Credentials file not found at path: {_options.CredentialsPath}", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new InvalidOperationException($"Unable to access credentials file at: {_options.CredentialsPath}", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to initialize Google Sheets service", ex);
        }
    }

    public IList<IList<object>> ReadRows()
    {
        try
        {
            var request = _sheetsService.Spreadsheets.Values.Get(
                _options.SpreadsheetId,
                _options.CertificateSheets
            );

            var response = request.Execute();
            return response.Values ?? [];
        }
        catch (Google.GoogleApiException ex)
        {
            throw new InvalidOperationException($"Google Sheets API error: {ex.Message}. Check your SpreadsheetId and Sheet name.", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to read data from Google Sheets", ex);
        }
    }
}