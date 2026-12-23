using BAL;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Model.BeneficiaryConsole;
using Serilog;
using Serilog.Sinks.MariaDB.Extensions;
using System.Globalization;
using TAHDCO;
using TAHDCO.Helpers.BackgroundProcessHelper;
using TAHDCO.Middleware;
using TAHDCO.Services;
using Utils;

 var builder = WebApplication.CreateBuilder(args);

EncryptDecrypt.IV = builder.Configuration["AESJWT:IV"];
EncryptDecrypt.Key = builder.Configuration["AESJWT:Key"];

EncryptDecrypt.publickey = builder.Configuration["EnDecodeKey:publickey"];
EncryptDecrypt.secretkey = builder.Configuration["EnDecodeKey:secretkey"];

Mail._SmtpServer = builder.Configuration["EmailConfig:CommonMailConfig:SmtpServer"];
Mail._Port = Convert.ToInt32(builder.Configuration["EmailConfig:CommonMailConfig:Port"]);
Mail._SSL = Convert.ToBoolean(builder.Configuration["EmailConfig:CommonMailConfig:SSL"]);
Mail._Email = builder.Configuration["EmailConfig:CommonMailConfig:Email"];
Mail._Password = builder.Configuration["EmailConfig:CommonMailConfig:Password"];
Mail._From = builder.Configuration["EmailConfig:CommonMailConfig:From"];

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Host.UseSerilog();
Log.Logger = new LoggerConfiguration().CreateBootstrapLogger();
builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration));
builder.Host.UseSerilog((hostContext, services, configuration) =>
{
    configuration.WriteTo.Console();
    configuration.WriteTo.MariaDB(connectionString, default, 50, 10000, default, default, "Logs", true, default, Serilog.Events.LogEventLevel.Warning);
});




builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
builder.Services.AddControllersWithViews().AddSessionStateTempDataProvider();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddHostedService<QueuedHostedService>();
builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();

builder.Services.AddScoped<IImageService, ImageService>();
builder.Services.AddSingleton<IGeneralConfigurationService, GeneralConfigurationService>();

var consoleOptions = new BeneficiaryConsoleOptions();
builder.Configuration.GetSection("BeneficiaryConsole").Bind(consoleOptions);
builder.Services.AddSingleton(consoleOptions);
var schedulerOptions = new ReportSchedulerOptions();
builder.Configuration.GetSection("ReportScheduler").Bind(schedulerOptions);
builder.Services.AddSingleton(schedulerOptions);
builder.Services.AddSingleton<IConsoleCache>(sp => new ConsoleMemoryCacheAdapter(sp.GetRequiredService<IMemoryCache>()));
builder.Services.AddSingleton<ConsoleExcelExportService>();
builder.Services.AddSingleton<ConsolePdfExportService>();
builder.Services.AddScoped<BeneficiaryConsoleBAL>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    string? readOnlyConn = cfg.GetConnectionString("BeneficiaryConsoleReadOnly");
    string effectiveConn = !string.IsNullOrWhiteSpace(readOnlyConn)
        ? readOnlyConn
        : (cfg.GetConnectionString("DefaultConnection") ?? string.Empty);
    return new BeneficiaryConsoleBAL(effectiveConn, sp.GetRequiredService<BeneficiaryConsoleOptions>(), sp.GetRequiredService<IConsoleCache>());
});
builder.Services.AddScoped<ReportScheduleBAL>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    string conn = cfg.GetConnectionString("DefaultConnection") ?? string.Empty;
    return new ReportScheduleBAL(conn, sp.GetRequiredService<BeneficiaryConsoleBAL>());
});
builder.Services.AddScoped<ReportSchedulerExecutionService>();
builder.Services.AddHostedService<ReportSchedulerHostedService>();

builder.Services.TryAddSingleton<IHttpContextAccessor, HttpContextAccessor>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Home";
                options.AccessDeniedPath = "/error/AccessDenied";

            });

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(120);
    options.Cookie.SameSite = SameSiteMode.Lax;  
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddMemoryCache();
//builder.Services.Configure<FormOptions>(x => x.ValueCountLimit = 20000);
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = long.MaxValue;
    options.ValueLengthLimit = int.MaxValue;
    options.MemoryBufferThreshold = int.MaxValue;
    options.KeyLengthLimit = int.MaxValue;
    options.ValueCountLimit = int.MaxValue;
});
builder.Services.AddMvc();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient<IDocumentIntelligenceService, DocumentIntelligenceService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Pixous API",
        Version = "v1"
    });

    // Include actions with explicit HTTP verb attributes ([HttpGet], [HttpPost], etc.)
    // and exclude MVC/helper methods without an HTTP method binding to avoid Swagger 500 errors
    c.DocInclusionPredicate((docName, apiDesc) =>
        !string.IsNullOrEmpty(apiDesc.HttpMethod));

    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
    c.CustomSchemaIds(type => type.FullName?.Replace("+", "."));
});


var app = builder.Build();

// Branding values (General Configuration) for code without dependency injection: BAL e-mail texts, model labels.
IGeneralConfigurationService generalConfigurationService = app.Services.GetRequiredService<IGeneralConfigurationService>();
Model.BrandContext.SettingsProvider = generalConfigurationService.GetSettings;

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/handle-exception");
    app.UseStatusCodePagesWithReExecute("/error/{0}");
    //app.UseRewriter(new RewriteOptions().AddRedirectToWww().AddRedirectToHttps());
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Pixous API v1");
});

app.UseHsts();

// Globalization

var culture = CultureInfo.CreateSpecificCulture("en-IN");
var dateformat = new DateTimeFormatInfo
{
    ShortDatePattern = "dd/MM/yyyy",
    LongDatePattern = "dd/MM/yyyy hh:mm:ss tt"
};
culture.DateTimeFormat = dateformat;

var tamilCulture = new CultureInfo("ta-IN");

var supportedCultures = new[] { culture, tamilCulture };

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture, culture),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures,
    RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new CookieRequestCultureProvider()
    }
});

// Globalization


app.UseSession();
app.UseHttpsRedirection();

app.UseStaticFiles();


app.UseRouting();

app.UseCookiePolicy();
app.UseAuthentication();

app.UseAuthorization();

app.UseDefaultFiles();

app.UseImageMiddlwware();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
