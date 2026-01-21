using Hydrotest.Configurations;
using Hydrotest.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Config
builder.Services.Configure<GoogleSheetsOptions>(
    builder.Configuration.GetSection("GoogleSheets"));

// Services
builder.Services.AddScoped<GoogleSheetsService>();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();

// Controllers
app.MapControllers();

app.Run();
