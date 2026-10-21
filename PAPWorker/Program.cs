// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using AutoMapper;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PAP.Domain.DAL;
using PAP.Domain.Tenant;
using PAPIntegration.Dtos;
using PAPIntegration.Serialization;
using PAPWorker;
using PAPWorker.Extensions;
using PAPWorker.Options;
using PAPWorker.Security;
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

// Connection strings
var stagingConnectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("StagingContext.Core"))
{ 
    Password = builder.Configuration["DbPassword"],
    Username = builder.Configuration["DbUsername"]
};

// Add Db Contexts
builder.Services.AddDbContext<StagingContext>(options =>
    options.UseNpgsql(stagingConnectionString.ConnectionString));

// Tenant support
builder.Services.AddSingleton<ITenantAccessor<string>, PAPTenantAccessor>();

// Configure json options for DTO handling
var _jsonOptions = new JsonSerializerOptions()
{
    PropertyNameCaseInsensitive = true
}; 

_jsonOptions.Converters.Add(new DtoEnumConverterFactory());
_jsonOptions.Converters.Add(new DtoDecimalConverterFactory());

builder.Services.AddSingleton(new JsonSerializerOptionsProvider(_jsonOptions));

// FDPG import module
builder.Services.AddFdpgImport(builder.Configuration);

// Register workers
// admin API only via mutual TLS (PAPWeb is the only caller); without configuration it is not available
var adminApi = builder.Configuration.GetSection(AdminApiOptions.Section).Get<AdminApiOptions>() ?? new();
if (adminApi.IsConfigured)
{
    builder.WebHost.ConfigureKestrel(kestrel => kestrel.ListenAdminApi(adminApi));
}

builder.Services.AddSingleton<FdpgWorker>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<FdpgWorker>());

// HSTS options
//builder.Services.AddHsts(options =>
//{
//    options.Preload = true;
//    options.IncludeSubDomains = true;
//});

// Prepare minimal API
var app = builder.Build();

// apply migration scripts async
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var stagingContext = services.GetRequiredService<StagingContext>();
    await stagingContext.Database.MigrateAsync();
}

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

// HSTS usage
//if (!app.Environment.IsDevelopment())
//{
//    app.UseHsts();
//}
//app.UseHttpsRedirection();

// Check mapping profiles
var mapper = app.Services.GetRequiredService<IMapper>();
mapper.ConfigurationProvider.AssertConfigurationIsValid();

// Get worker instance to control endpoints
var fdpgWorker = app.Services.GetRequiredService<FdpgWorker>();

// Worker API
if (adminApi.IsConfigured)
{
    app.MapAdminApi(adminApi, () => fdpgWorker.IsPaused, fdpgWorker.Pause, fdpgWorker.Resume);
}
else
{
    app.Logger.LogWarning("Admin API (pause/resume/status) is disabled: section {Section} is not configured.", AdminApiOptions.Section);
}

app.Run();
