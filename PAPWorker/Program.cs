using AutoMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using PAP.Domain.DAL;
using PAP.Domain.Tenant;
using PAPWorker;
using PAPWorker.Dtos;
using PAPWorker.Serialization;
using PAPWorker.Services;
using PAPWorker.Workers;
using Serilog;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Activate serilog
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext();
});

// Omit the license key configuration and mute the license message category name automapper
builder.Logging.AddFilter("LuckyPennySoftware.AutoMapper.License", LogLevel.None);

// Connection strings
var papConnectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("PAPContext.Core"))
{ Password = builder.Configuration["DbPassword"] };

var identityConnectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("IdentityContext.Core"))
{ Password = builder.Configuration["DbPassword"] };

// Tenant support for DbContext
builder.Services.AddSingleton<ITenantAccessor<string>, PAPTenantAccessor>();

// Add Db Contexts
builder.Services.AddDbContext<PAPContext>(options => options
    .UseNpgsql(papConnectionString.ConnectionString)
    .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddSerilog()))
    );

builder.Services.AddDbContext<IdentityContext>(options => options
    .UseNpgsql(identityConnectionString.ConnectionString)
    .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddSerilog()))
    );

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfiles>());

// Keycloak and http handler
builder.Services.Configure<KeycloakOptions>(builder.Configuration.GetSection("Keycloak"));
builder.Services.Configure<FDPG_ApiOptions>(builder.Configuration.GetSection("FDPGApi"));

// Configure json options
var _jsonOptions = new JsonSerializerOptions()
{
    PropertyNameCaseInsensitive = true
}; 

_jsonOptions.Converters.Add(new DtoEnumConverterFactory());
_jsonOptions.Converters.Add(new DtoDecimalConverterFactory());

JsonSerializerOptionsProvider jsonSerializerOptionsProvider = new(_jsonOptions);
builder.Services.AddSingleton(jsonSerializerOptionsProvider);

// Add keycloak token service
builder.Services.AddSingleton<ITokenService, KeycloakTokenService>();
builder.Services.AddSingleton<KeycloakAuthHandler>();

// Add http client
builder.Services.AddHttpClient<IProposalService, ProposalService>((sp, client) =>
{
    var options = sp.GetRequiredService<IOptions<FDPG_ApiOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
})
.AddHttpMessageHandler<KeycloakAuthHandler>();

// Register workers
builder.Services.AddSingleton<FdpgWorker>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<FdpgWorker>());

// Prepare minimal API
var app = builder.Build();

// Give orientation
app.Lifetime.ApplicationStarted.Register(() =>
{
    var server = app.Services.GetRequiredService<IServer>();
    var addresses = server.Features.Get<IServerAddressesFeature>()?.Addresses;

    if (addresses is not null)
    {
        foreach (var addr in addresses)
            app.Logger.LogInformation("Now listening on: {addr}", addr);
    }
});

// Request Logging
app.UseSerilogRequestLogging();

// Check mapping profiles
var mapper = app.Services.GetRequiredService<IMapper>();
mapper.ConfigurationProvider.AssertConfigurationIsValid();

// Get worker instance
var fdpgWorker = app.Services.GetRequiredService<FdpgWorker>();

// Worker API
app.MapPost("/pause", () =>
{
    fdpgWorker.Pause();
    return Results.Ok("FdpgWorker paused");
});

app.MapPost("/resume", () =>
{
    fdpgWorker.Resume();
    return Results.Ok("FdpgWorker resumed");
});

app.MapGet("/status", () =>
{
    return Results.Ok(new { Paused = fdpgWorker.IsPaused });
});

// start webserver + worker
app.Run();
