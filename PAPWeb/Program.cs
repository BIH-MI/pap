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

using FluentValidation;
using MailKit.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Resources;
using PAP.Web.Data;
using PAP.Web.Extensions;
using PAP.Web.Models.Mappers;
using PAP.Web.Models.ModelBinder;
using PAP.Web.Models.ViewModels.Email;
using PAP.Web.Services.BackgroundServices;
using PAP.Web.Services.Common;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.Worker;
using PAP.Web.Services.Ldap;
using PAP.Web.Shared.Authentication;
using Microsoft.AspNetCore.Authentication;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Authorization.Access;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Common;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Middleware;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;
using RazorLight;
using Serilog;
using System.Globalization;
using System.Reflection;
using System.Security.Claims;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

static string GetClientIp(HttpContext context) =>
    context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

// Logging
builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
);

// Connection strings
var identityConnectionString = new NpgsqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("IdentityContext.Core"))
{
    Password = builder.Configuration["DbPassword"],
    Username = builder.Configuration["DbUsername"]
};

var papConnectionString = new NpgsqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("PAPContext.Core"))
{
    Password = builder.Configuration["DbPassword"],
    Username = builder.Configuration["DbUsername"]
};

var stagingConnectionString = new NpgsqlConnectionStringBuilder(
    builder.Configuration.GetConnectionString("StagingContext.Core"))
{
    Password = builder.Configuration["DbPassword"],
    Username = builder.Configuration["DbUsername"]
};

// DbContexts
builder.Services.AddDbContext<PAPContext>(options =>
    options.UseNpgsql(papConnectionString.ConnectionString));

// effective access per request (variant A): cache invalidated by every relevant identity change
builder.Services.AddSingleton<AccessCacheInvalidator>();
builder.Services.AddSingleton<IdentityAccessInterceptor>();
builder.Services.AddScoped<EffectiveAccessResolver>();
builder.Services.AddScoped<IClaimsTransformation, PapClaimsTransformation>();

builder.Services.AddDbContext<IdentityContext>((services, options) =>
    options.UseNpgsql(identityConnectionString.ConnectionString)
        .AddInterceptors(services.GetRequiredService<IdentityAccessInterceptor>()));

builder.Services.AddDbContext<StagingContext>(options =>
    options.UseNpgsql(stagingConnectionString.ConnectionString));

// Identity / LDAP
builder.Services.Configure<PasswordHasherOptions>(options =>
    options.IterationCount = 600_000);

builder.Services.Configure<LdapOptions>(
    builder.Configuration.GetSection("LdapSettings"));

builder.Services.AddScoped<ILdapService, LdapService>();

var identityBuilder = builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;

    options.SignIn.RequireConfirmedAccount = true;
    options.SignIn.RequireConfirmedEmail = true;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;

    options.Tokens.ProviderMap.Add(
        "CustomEmailConfirmation",
        new TokenProviderDescriptor(typeof(CustomEmailConfirmationTokenProvider<ApplicationUser>)));

    options.Tokens.EmailConfirmationTokenProvider = "CustomEmailConfirmation";
})
.AddEntityFrameworkStores<IdentityContext>()
.AddUserManager<UserManager>()
.AddUserStore<UserStore>()
.AddRoleManager<RoleManager>()
.AddDefaultTokenProviders()
.AddTokenProvider<CustomEmailConfirmationTokenProvider<ApplicationUser>>(
    nameof(CustomEmailConfirmationTokenProvider<ApplicationUser>));

builder.Services.Configure<SecurityStampValidatorOptions>(o =>
    o.ValidationInterval = TimeSpan.FromMinutes(1));

identityBuilder.AddSignInManager<ApplicationSignInManager>();

builder.Services.AddMultiTenancy()
    .WithStore<TenantStore>()
    .WithResolutionStrategy<UserResolutionStrategy>();

builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, PAPUserClaimsPrincipalFactory>();

// Security / Cookies
// keys for cookies and antiforgery tokens survive a new container when DataProtection:KeysPath is a volume
builder.Services.AddPapDataProtection(builder.Configuration);

builder.Services.AddAntiforgery(options =>
{
    options.FormFieldName = "AntiforgeryFieldname";
    options.HeaderName = "X-CSRF-TOKEN-HEADERNAME";
    options.Cookie.HttpOnly = true;
    options.SuppressXFrameOptionsHeader = false;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.Configure<DataProtectionTokenProviderOptions>(o =>
    o.TokenLifespan = TimeSpan.FromHours(3));

builder.Services.AddHsts(options =>
{
    options.IncludeSubDomains = true;
    options.Preload = true;
});

if (!int.TryParse(builder.Configuration["PreferredCookieTimeout"], out var cookieTimeout) || cookieTimeout <= 0)
{
    cookieTimeout = 30;
}

builder.Services.ConfigureApplicationCookie(options =>
{
    options.AccessDeniedPath = new PathString("/Identity/Account/AccessDenied");
    options.Cookie.Name = "PAPCookie";
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(cookieTimeout);
    options.SlidingExpiration = true;
    options.LoginPath = new PathString("/Identity/Account/Login");
    options.LogoutPath = new PathString("/Identity/Account/LogOut");
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.IsEssential = true;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;

    // security stamp check as configured by Identity, plus on every request: a deleted or deactivated
    // account ends the cookie session immediately (effective access is cached, see EffectiveAccessResolver)
    options.Events.OnValidatePrincipal = async context =>
    {
        await SecurityStampValidator.ValidatePrincipalAsync(context);
        if (context.Principal?.Identity?.IsAuthenticated != true)
            return;

        var userId = context.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
        var access = string.IsNullOrEmpty(userId)
            ? null
            : await context.HttpContext.RequestServices.GetRequiredService<EffectiveAccessResolver>().GetAsync(userId);

        if (access is null || access.IsLockedOutPermanent)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);
        }
    };
});

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .AddRequirements(new UserApprovedRequirement())
        .Build();

    // system functions (global roles and permissions, worker); independent of tenant permissions
    options.AddPolicy(SystemAdminRequirement.PolicyName, policy => policy
        .RequireAuthenticatedUser()
        .AddRequirements(new UserApprovedRequirement(), new SystemAdminRequirement()));
})
.AddSingleton<IAuthorizationMiddlewareResultHandler, PAPAuthorizationMiddlewareResultHandler>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();
}

// Localization / MVC
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.ApplyCurrentCultureToResponseHeaders = true;

    List<CultureInfo> supportedCultures =
    [
        new("de"),
        new("en")
    ];

    options.DefaultRequestCulture = new("de");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddLocalization();

builder.Services.AddMvc(o =>
{
    o.ModelMetadataDetailsProviders.Add(new CustomValidationMetadataProvider());
})
.AddDataAnnotationsLocalization(options =>
{
    options.DataAnnotationLocalizerProvider = (type, factory) =>
        factory.Create(typeof(Resource));
});

// Mappers (Mapperly, generated at compile time)
builder.Services.AddPapMappers();

// Business / Auth / Integration
builder.Services.AddPapManagersAndStores();
builder.Services.AddAuth(builder.Configuration);
builder.Services.AddPapServicePrincipals();
builder.Services.AddPapBackgroundConsumers(builder.Configuration);
builder.Services.AddScoped<IProjectAliasService, ProjectAliasService>();

// Razor / Email
builder.Services.AddRazorLightEngine(() => new RazorLightEngineBuilder()
    .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates"))
    .UseMemoryCachingProvider()
    .Build());

var emailOptions = builder.Configuration
    .GetSection(EMailServiceOptions.EMailSettings)
    .Get<EMailServiceOptions>();

var pickupDir = Path.Combine(Path.GetTempPath(), emailOptions!.PickupDirectory);
if (!Directory.Exists(pickupDir))
{
    Directory.CreateDirectory(pickupDir);
}

builder.Services.AddFluentEmail(emailOptions.From, emailOptions.FromName)
    .AddInjectedRazorRenderer();
// own sender on MailKit 4, same settings as the former FluentEmail.MailKit sender
var mailSettings = new PapMailKitSender.Settings
{
    User = emailOptions.User,
    Password = emailOptions.Password,
    Server = emailOptions.Host,
    Port = emailOptions.Port,
    RequiresAuthentication = !string.IsNullOrEmpty(emailOptions.Password),
    SocketOptions = !string.IsNullOrEmpty(emailOptions.Password)
        ? SecureSocketOptions.StartTls
        : SecureSocketOptions.None,
    UsePickupDirectory = emailOptions.UsePickupDirectory,
    PickupDirectory = pickupDir
};
builder.Services.AddScoped<FluentEmail.Core.Interfaces.ISender>(sp =>
    new PapMailKitSender(mailSettings, sp.GetRequiredService<ILogger<PapMailKitSender>>()));

builder.Services.AddScoped<IEmailService, EmailService>();

// Validation
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

// Multipart/Form-Limit
const long MaxBodySize = 40 * 1024 * 1024;

builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = MaxBodySize;
});

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<AutoValidateAntiforgeryTokenAttribute>();
    options.Filters.Add<LastActivityFilterAttribute>();
    // FluentValidation validators of the action arguments (replaces FluentValidation.AspNetCore)
    options.Filters.Add<FluentValidationFilter>();
})
.AddSessionStateTempDataProvider();

builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    options.ModelBinderProviders.Insert(0, new TrimStringModelProvider());
});

builder.Services.AddHttpContextAccessor();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

builder.Services.AddMemoryCache();

var globalPermitLimit = builder.Configuration.GetValue("RateLimiting:GlobalPermitLimit", 300);

// Local, single-instance request limiting. Forwarded headers are intentionally
// not used here because this deployment is not behind a trusted proxy.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (context, _) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = "60";
        return ValueTask.CompletedTask;
    };

    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
        RateLimitPartition.GetFixedWindowLimiter(
            $"global:{GetClientIp(context)}",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = globalPermitLimit,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    options.AddPolicy("login-get", context => CreateClientPolicy(context, 60));
    options.AddPolicy("login-post", CreateLoginPolicy);
    options.AddPolicy("validate-username", context => CreateClientPolicy(context, 20));
    options.AddPolicy("external-login-callback", context => CreateClientPolicy(context, 10));
    options.AddPolicy("external-login-confirmation", context => CreateClientPolicy(context, 10));
    options.AddPolicy("forgot-password", context => CreateClientPolicy(context, 10));
    options.AddPolicy("reset-password", context => CreateClientPolicy(context, 10));
});

FixedWindowRateLimiterOptions CreateClientPolicyOptions(int requests) => new()
{
    PermitLimit = requests,
    Window = TimeSpan.FromMinutes(1),
    QueueLimit = 0,
    AutoReplenishment = true
};

RateLimitPartition<string> CreateClientPolicy(HttpContext context, int requests) =>
    RateLimitPartition.GetFixedWindowLimiter(
        $"endpoint:{GetClientIp(context)}",
        _ => CreateClientPolicyOptions(requests));

RateLimitPartition<string> CreateLoginPolicy(HttpContext context) =>
    RateLimitPartition.GetFixedWindowLimiter(
        context.Items.TryGetValue(LoginRateLimitMiddleware.AccountKeyItem, out var accountKey)
            && accountKey is string key
            ? $"login-account:{key}"
            : $"login-ip:{GetClientIp(context)}",
        _ => CreateClientPolicyOptions(5));

// worker administration (mutual TLS to the PAPWorker admin API)
var workerAdminOptions = builder.Configuration.GetSection(WorkerAdminOptions.Section).Get<WorkerAdminOptions>() ?? new();
builder.Services.Configure<WorkerAdminOptions>(builder.Configuration.GetSection(WorkerAdminOptions.Section));
builder.Services.AddHttpClient<IWorkerAdminClient, WorkerAdminClient>(client =>
    {
        if (workerAdminOptions.IsConfigured)
            client.BaseAddress = new Uri(workerAdminOptions.BaseUrl!.TrimEnd('/') + "/");
        client.Timeout = TimeSpan.FromSeconds(5);
    })
    .ConfigurePrimaryHttpMessageHandler(() => WorkerAdminClient.CreateHandler(workerAdminOptions));

// external services / helpers
builder.Services.AddExternalDataServices(builder.Configuration);
builder.Services.AddSingleton<IntHasher>();
// imported HTML descriptions (FDPG): allowlist sanitizer for storing and showing
builder.Services.AddSingleton<PAP.Web.Shared.Html.IImportedHtmlSanitizer, PAP.Web.Shared.Html.ImportedHtmlSanitizer>();

// Kestrel
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(2);
    serverOptions.Limits.MaxConcurrentConnections = 100;
    serverOptions.Limits.MaxConcurrentUpgradedConnections = 100;
    serverOptions.Limits.MaxRequestBodySize = MaxBodySize;
    serverOptions.Limits.RequestHeadersTimeout = TimeSpan.FromMinutes(1);
    serverOptions.Limits.Http2.MaxStreamsPerConnection = 100;
    serverOptions.Limits.Http2.KeepAlivePingDelay = TimeSpan.FromSeconds(30);
    serverOptions.Limits.Http2.KeepAlivePingTimeout = TimeSpan.FromMinutes(1);
    serverOptions.AddServerHeader = false;
});

var app = builder.Build();

// Forwarded headers
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost
});

// Middleware
app.UseMiddleware<HostHeaderValidationMiddleware>();
app.UseSerilogRequestLogging();

// Logger
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
var logger = loggerFactory.CreateLogger<Program>();

logger.LogInformation("Application Name: {Text}", builder.Environment.ApplicationName);
logger.LogInformation("Environment Name: {Text}", builder.Environment.EnvironmentName);
logger.LogInformation("ContentRoot Path: {Text}", builder.Environment.ContentRootPath);
logger.LogInformation("WebRootPath: {Text}", builder.Environment.WebRootPath);

// Assembly versions
var assemblies = new[]
{
    typeof(Program).Assembly,
    typeof(IdentityContext).Assembly,
    typeof(Resource).Assembly
};

foreach (var asm in assemblies)
{
    var version = asm
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
        ?.InformationalVersion;

    logger.LogInformation("{Assembly} => {Version}",
        asm.GetName().Name,
        version);
}

// only in Development
if (app.Environment.IsDevelopment())
{
    foreach (var c in builder.Configuration.AsEnumerable())
    {
        if (string.IsNullOrWhiteSpace(c.Key))
        {
            continue;
        }

        var isSensitive =
            c.Key.Contains("Password", StringComparison.OrdinalIgnoreCase) ||
            c.Key.Contains("Secret", StringComparison.OrdinalIgnoreCase) ||
            c.Key.Contains("Token", StringComparison.OrdinalIgnoreCase) ||
            c.Key.Contains("ConnectionString", StringComparison.OrdinalIgnoreCase);

        logger.LogInformation("{Key} = {Value}",
            c.Key,
            isSensitive ? "***" : c.Value);
    }
}

// Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var adminEmail = app.Configuration["AdminEmailAdress"];
    var initialAdminPwd = app.Configuration["InitialAdminPassword"];

    await SeedData.Initialize(
        services,
        string.IsNullOrWhiteSpace(initialAdminPwd) ? "admin123$" : initialAdminPwd,
        string.IsNullOrWhiteSpace(adminEmail) ? "admin@example.test" : adminEmail);

    await SeedData.EnsureSystemAdminAsync(
        services,
        string.IsNullOrWhiteSpace(adminEmail) ? "admin@example.test" : adminEmail);

    await SeedCatalogs.Seed(services);

    if (app.Environment.IsDevelopment())
    {
        await SeedData.SeedUser(
            services,
            string.IsNullOrWhiteSpace(initialAdminPwd) ? "admin123$" : initialAdminPwd);

        await SeedData.SeedPAPDb(services);

        var discriminator = services
            .GetRequiredService<IOptions<DataProtectionOptions>>()
            .Value.ApplicationDiscriminator;

        logger.LogInformation("ApplicationDiscriminator: {ApplicationDiscriminator}", discriminator);
    }

    // the start notification must not prevent the start, e.g. when the mail server is not reachable
    if (services.GetRequiredService<IEmailService>() is EmailService emailService)
    {
        try
        {
            await emailService.SendEmailAsync(
            string.IsNullOrWhiteSpace(adminEmail) ? string.Empty : adminEmail,
            EmailService.EMAILGENERIC,
            new SendEmailModel
            {
                Fullname = "Administrator",
                Header = "Application started",
                Message = "PAP has been started",
                Subject = "PAP"
            });
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Start notification to the administrator could not be sent.");
        }
    }
}

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var localizationOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(localizationOptions.Value);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseMiddleware<LoginRateLimitMiddleware>();
app.UseRouting();
app.UseRateLimiter();

// tenant and permission claims are resolved per request by PapClaimsTransformation
app.UseAuthentication();
app.UseAuthorization();

app.UseValidateEmail();
app.UseRequestCulture();

app.MapRazorPages();

app.MapControllerRoute(
    name: "Identity",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

await app.RunAsync();

public partial class Program;
