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

using FluentEmail.MailKitSmtp;
using FluentValidation;
using FluentValidation.AspNetCore;
using MailKit.Security;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using PAP.Domain.DAL;
using PAP.Domain.Models.Identity;
using PAP.Resources;
using PAP.Web.Data;
using PAP.Web.Extensions;
using PAP.Web.Models.ModelBinder;
using PAP.Web.Models.ViewModels.Email;
using PAP.Web.Services.BackgroundServices;
using PAP.Web.Services.EmailService;
using PAP.Web.Services.Ldap;
using PAP.Web.Shared.Authentication;
using PAP.Web.Shared.Authorization;
using PAP.Web.Shared.Claims;
using PAP.Web.Shared.Filters;
using PAP.Web.Shared.Middleware;
using PAP.Web.Shared.Permission;
using PAP.Web.Shared.Person;
using PAP.Web.Shared.Projects;
using PAP.Web.Shared.Requests;
using PAP.Web.Shared.Role;
using PAP.Web.Shared.Tenant;
using PAP.Web.Shared.User;
using RazorLight;
using Serilog;
using System.Globalization;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration) // load configuration from appsettings.json
    .ReadFrom.Services(services)
);

// Add services to the container.
var identityConnectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("IdentityContext.Core"))
{ Password = builder.Configuration["DbPassword"], Username = builder.Configuration["DbUsername"] };

var papConnectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("PAPContext.Core"))
{ Password = builder.Configuration["DbPassword"], Username = builder.Configuration["DbUsername"] };

var stagingConnectionString = new NpgsqlConnectionStringBuilder(builder.Configuration.GetConnectionString("StagingContext.Core"))
{ Password = builder.Configuration["DbPassword"], Username = builder.Configuration["DbUsername"] };

builder.Services.AddDbContext<PAPContext>(options => options
    .UseNpgsql(papConnectionString.ConnectionString)
    .UseLoggerFactory(LoggerFactory.Create(logger => logger.AddSerilog()))
    );

builder.Services.AddDbContext<IdentityContext>(options => options
    .UseNpgsql(identityConnectionString.ConnectionString)
    .UseLoggerFactory(LoggerFactory.Create(logger => logger.AddSerilog()))
    );

builder.Services.AddDbContext<StagingContext>(options => options
    .UseNpgsql(stagingConnectionString.ConnectionString)
    .UseLoggerFactory(LoggerFactory.Create(logger => logger.AddSerilog()))
    );

builder.Services.Configure<PasswordHasherOptions>(options => options.IterationCount = 600_000);

builder.Services.Configure<LdapOptions>(builder.Configuration.GetSection("LdapSettings"));
builder.Services.AddScoped<ILdapService, LdapService>();

builder.Services.AddScoped<IUserRoleTenantStore, UserRoleTenantStore>();
builder.Services.AddScoped<IUserRoleTenantManager, UserRoleTenantManager>();

var identityBuilder = builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    // Default Password settings.
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 1;
    options.SignIn.RequireConfirmedAccount = true;
    options.SignIn.RequireConfirmedEmail = true;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings.
    options.User.AllowedUserNameCharacters =
    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
    options.Tokens.ProviderMap.Add(
        "CustomEmailConfirmation",
        new TokenProviderDescriptor(
            typeof(CustomEmailConfirmationTokenProvider<ApplicationUser>)));
    options.Tokens.EmailConfirmationTokenProvider = "CustomEmailConfirmation";
})
    .AddEntityFrameworkStores<IdentityContext>()
    .AddUserManager<UserManager>()
    .AddUserStore<UserStore>()
    .AddRoleManager<RoleManager>()

    .AddDefaultTokenProviders()
    .AddTokenProvider<CustomEmailConfirmationTokenProvider<ApplicationUser>>(nameof(CustomEmailConfirmationTokenProvider<ApplicationUser>));

// Force Identity's security stamp to be validated every minute.
builder.Services.Configure<SecurityStampValidatorOptions>(o =>
                   o.ValidationInterval = TimeSpan.FromMinutes(1));

identityBuilder.AddSignInManager<ApplicationSignInManager>();

builder.Services.AddMultiTenancy().WithStore<TenantStore>().WithResolutionStrategy<UserResolutionStrategy>();

// custom add user claims principal factory to prevent multiple claim values for the same claim type => uses MultiTenancy
builder.Services.AddScoped<IUserClaimsPrincipalFactory<ApplicationUser>, PAPUserClaimsPrincipalFactory>();

builder.Services.AddAntiforgery(options =>
{
    // Set Cookie properties using CookieBuilder properties�.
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

// configure Identity Services cookie
if (!int.TryParse(builder.Configuration["PreferredCookieTimeout"], out int cookieTimeout) || cookieTimeout <= 0)
{
    cookieTimeout = 30; // fallback to 30 minutes if the value is not set or is invalid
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

    // ReturnUrlParameter requires
    // using Microsoft.AspNetCore.Authentication.Cookies;
    options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
});

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser() // always authenticate here
            .AddRequirements(new UserApprovedRequirement()) // only let approved users access
            .Build();
}).AddSingleton<IAuthorizationMiddlewareResultHandler, PAPAuthorizationMiddlewareResultHandler>();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();
}

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.ApplyCurrentCultureToResponseHeaders = true;
    List<CultureInfo> supportedCultures =
    [
        new("de"),
        new("en"),
    ];
    options.DefaultRequestCulture = new("de"); // that set the default request culture
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

builder.Services.AddLocalization();

// localized validation messages
builder.Services.AddMvc(o =>
{
    o.ModelMetadataDetailsProviders.Add(new CustomValidationMetadataProvider());
})
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(Resource));
    });

builder.Services.AddAutoMapper(_ => { },
    AppDomain.CurrentDomain.GetAssemblies()); // add mappings in whole assembly

builder.Services.AddScoped<ProjectManager>();

builder.Services.AddScoped<PersonManager>();

builder.Services.AddScoped<RequestManager>();

builder.Services.AddScoped<PermissionManager>();

builder.Services.AddAuth(builder.Configuration); // inclusive permissions

// razor light
builder.Services.AddRazorLightEngine(() => new RazorLightEngineBuilder()
                                         .UseFileSystemProject(Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates"))
                                         .UseMemoryCachingProvider()
                                         .Build());

var emailOptions = builder.Configuration.GetSection(EMailServiceOptions.EMailSettings).Get<EMailServiceOptions>();
var pickupDir = Path.Combine(Path.GetTempPath(), emailOptions!.PickupDirectory);
if (!Directory.Exists(pickupDir)) Directory.CreateDirectory(pickupDir); // make sure pickupdir exists

builder.Services.AddFluentEmail(emailOptions!.From, emailOptions!.FromName)
    .AddInjectedRazorRenderer() // extra renderer to allow @inject, path for searching for layout-templates
    .AddMailKitSender(new SmtpClientOptions
    {
        User = emailOptions!.User,
        Password = emailOptions!.Password,
        Server = emailOptions!.Host,
        Port = emailOptions!.Port,
        UseSsl = !string.IsNullOrEmpty(emailOptions!.Password),
        MailPickupDirectory = pickupDir,
        RequiresAuthentication = !string.IsNullOrEmpty(emailOptions!.Password),
        UsePickupDirectory = emailOptions.UsePickupDirectory,
        SocketOptions = !string.IsNullOrEmpty(emailOptions!.Password) ? SecureSocketOptions.StartTls : SecureSocketOptions.None,
    });
builder.Services.AddTransient<IEmailService, EmailService>();

builder.Services.AddFluentValidationAutoValidation().AddFluentValidationClientsideAdapters(); // add autovalidation

builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly()); // add validators in whole assembly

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
}).AddSessionStateTempDataProvider(); // for tempdata usage

builder.Services.AddControllers(
    options =>
    {
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
        options.ModelBinderProviders.Insert(0, new TrimStringModelProvider());
    });

builder.Services.AddHttpContextAccessor(); // access httpcontext in services

builder.Services.AddSession();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddTransient<ProjectMachine>();

// configure webserver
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

// add caching service
builder.Services.AddMemoryCache();

// add optional GitLab-service, redCap-service or any other
builder.Services.AddExternalDataServices(builder.Configuration);

// provides access to principal and connects Person to principal (user or service)
builder.Services.AddScoped<ICurrentPrincipalAccessor, CurrentPrincipalAccessor>();
builder.Services.AddScoped<IPersonResolver, PersonResolver>();

builder.Services.AddScoped<IServicePrincipalRoleTenantManager, ServicePrincipalRoleTenantManager>();
builder.Services.AddScoped<IServicePrincipalClaimsFactory, ServicePrincipalClaimsFactory>();

// add background services
//builder.Services.AddHostedService<CommonBackgroundService>();
builder.Services.Configure<StagingConsumerOptions>(
    builder.Configuration.GetSection("StagingConsumer"));

builder.Services.AddSingleton<IBackgroundExecutionContextAccessor, BackgroundExecutionContextAccessor>();

builder.Services.AddScoped<IServicePrincipalStore, ServicePrincipalStore>();
builder.Services.AddScoped<IServicePrincipalExecutionScopeFactory, ServicePrincipalExecutionScopeFactory>();

builder.Services.AddScoped<IStagingProposalConsumer, StagingProposalConsumer>();

builder.Services.AddHostedService<StagingProposalConsumerHostedService>();

// creats a salted hash for externalisation of ids
builder.Services.AddSingleton<IntHasher>();

// configure the request pipeline.
var app = builder.Build();

// if we are behind a load balancer or proxy, for host header injection prevention
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedHost,
    // KnownProxies = { IPAddress.Parse("192.168.1.1") }
    // KnownNetworks = { new IPNetwork(IPAddress.Parse("192.168.1.0"), 24) } // if you we have multiple trusted proxies
});

// add request header validation
app.UseMiddleware<HostHeaderValidationMiddleware>();

// add serilog request logging
app.UseSerilogRequestLogging();

// get logger by logger factory
var loggerFactory = app.Services.GetRequiredService<ILoggerFactory>();
var logger = loggerFactory.CreateLogger<Program>();

logger.LogInformation("Application Name: {Text}", builder.Environment.ApplicationName);
logger.LogInformation("Environment Name: {Text}", builder.Environment.EnvironmentName);
logger.LogInformation("ContentRoot Path: {Text}", builder.Environment.ContentRootPath);
logger.LogInformation("WebRootPath: {Text}", builder.Environment.WebRootPath);

// log versions of assemblies
var assemblies = new[]
{
    typeof(Program).Assembly, // web
    typeof(IdentityContext).Assembly, // domain
    typeof(Resource).Assembly // resources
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

if (app.Environment.IsDevelopment()) // don't use that for production
{
    // log environment variables
    foreach (var c in builder.Configuration.AsEnumerable())
    {
        logger.LogInformation(message: "{P1} = {P2}", c.Key, c.Value);
    }
}

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    // apply standard admin user seed (including admin person) with InitialAdminPassword and AdminEmailAdress
    var adminEmail = app.Configuration["AdminEmailAdress"];
    var initialAdminPwd = app.Configuration["InitialAdminPassword"];

    await SeedData.Initialize(services,
        string.IsNullOrWhiteSpace(initialAdminPwd) ? "admin123$" : initialAdminPwd,
        string.IsNullOrWhiteSpace(adminEmail) ? "admin@pap.de" : adminEmail);

    // apply icd-10 catalog seed
    // has to be run once or the other seeds fails but takes a while
    // seeds materials & diseases
    await SeedCatalogs.Seed(services);

    if (app.Environment.IsDevelopment())
    {
        // create test Users (identity) with InitialAdminPassword
        await SeedData.SeedUser(services,
            string.IsNullOrWhiteSpace(initialAdminPwd) ? "admin123$" : initialAdminPwd);

        // create test Persons and Projects 
        await SeedData.SeedPAPDb(services);

        var discriminator = app.Services.GetRequiredService<IOptions<DataProtectionOptions>>().Value.ApplicationDiscriminator;
        logger.LogInformation("ApplicationDiscriminator: {ApplicationDiscriminator}", discriminator);
    }

    if (services.GetRequiredService<IEmailService>() is EmailService email)
    {
        await email.SendEmailAsync(
            string.IsNullOrWhiteSpace(adminEmail) ? string.Empty : adminEmail, 
            EmailService.EMAILGENERIC, 
            new SendEmailModel()
        { Fullname = "Administrator", Header = "Application started", Message = "PAP has been started", Subject = "PAP" });
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseMigrationsEndPoint(); // migrations will be applied
    app.UseExceptionHandler("/Home/ErrorLocalDevelopment");
}
else
{
    app.UseExceptionHandler("/Home/Error");

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

var localizationOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(localizationOptions?.Value!);

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();

app.UseAuthentication();
app.UseMultiTenancy();
app.UseAuthorization();

app.UseValidateEmail();
app.UseRequestCulture();

app.MapRazorPages();

app.MapControllerRoute(
    name: "Identity",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );

await app.RunAsync();