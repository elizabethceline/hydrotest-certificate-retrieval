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

        GoogleCredential credential;
        using (var stream = new FileStream(_options.CredentialsPath, FileMode.Open, FileAccess.Read))
        {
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

    public IList<IList<object>> ReadRows(string range)
    {
        var request = _sheetsService.Spreadsheets.Values.Get(
            _options.SpreadsheetId,
            range
        );

        var response = request.Execute();
        return response.Values ?? new List<IList<object>>();
    }
}