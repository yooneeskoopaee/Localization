using System.Globalization;
using LocalizationApi.LocalizationResources;
using LocalizationApi.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.Localization;

var builder = WebApplication.CreateBuilder(args);

// Localization services
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("fa")
};

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    // Read language from Accept-Language header
    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});

var app = builder.Build();

// Apply localization middleware early
app.UseRequestLocalization();

app.MapPost("/echo", async (
    HttpContext context,
    IStringLocalizer<Messages> localizer) =>
{
    var request = await context.Request.ReadFromJsonAsync<EchoRequest>();

    if (request is null || string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new
        {
            error = localizer["MessageIsRequired"].Value
        });
    }

    return Results.Ok(new
    {
        message = string.Format(localizer["YouSaid"].Value, request.Message)
    });
});

app.Run();
