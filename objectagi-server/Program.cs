using FrontEndObjectAGI.Server;
using FrontEndObjectAGI.Server.Controllers;
using FrontEndObjectAGI.Server.Data;
using FrontEndObjectAGI.Server.M_MessengerApi;
using FrontEndObjectAGI.Server.Models;
using IntelligenceAnalytics.Data;
using IntelligenceAnalytics.Seeders;
using M_Data;
using M_Models;
using M_Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using ObjectAGI;
using ObjectAGI.Backend.Data;
using ObjectAGI.Backend.Models;
using Resend;
using System.Text;

// Bind Kestrel to Cloud Run's injected PORT environment variable (defaults to 8080)
/*var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
Environment.SetEnvironmentVariable("ASPNETCORE_URLS", $"http://0.0.0.0:{port}");*/


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.MaxDepth = 128;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ====================== IDENTITY + JWT ======================
builder.Services.AddDbContext<ObjectAGI.Backend.Data.ApplicationDBContext_Authentication>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("UsersConnection")));

builder.Services.AddIdentity<Users, IdentityRole>()
    .AddEntityFrameworkStores<ObjectAGI.Backend.Data.ApplicationDBContext_Authentication>()
    .AddDefaultTokenProviders();

var jwtKey = builder.Configuration["Jwt:Key"] ?? Environment.GetEnvironmentVariable("JWT_SECRET") ?? throw new InvalidOperationException("JWT_SECRET not set.");


// Register Resend with your API key via environment variable
//builder.Services.AddSingleton<IResend>(_ => ResendClient.Create(Environment.GetEnvironmentVariable("RESEND_API_KEY") ?? ""));

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),

        // Allow 5 minutes of clock drift (good default)
        ClockSkew = TimeSpan.FromMinutes(5)
    };
});

builder.Services.AddAuthorization();

// ====================== ALL OTHER DBCONTEXTS ======================
builder.Services.AddDbContext<DbContextClass_SpatialEnvironment>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SpatialDb")));

builder.Services.AddDbContext<ApplicationDbContextAge>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextConversions>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextFeaturesWidgetData>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextGender>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextGithubIssueDailySeries>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextImpressions>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextIssuesWidgetData>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextLanguage>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextNewVsReturning>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextOverdueWidgetData>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<FrontEndObjectAGI.Server.Data.UI_NotificationsContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("UI_NotificationsConnection")));

// --- Settings Module DbContext Registrations ---
builder.Services.AddDbContext<DBContext_AccountOverview>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountOverviewConnection")));

builder.Services.AddDbContext<DBContext_AccountSecurity>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountSecurityConnection")));

builder.Services.AddDbContext<DBContext_AccountPrivacy>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountPrivacyConnection")));

builder.Services.AddDbContext<DBContext_AccountDataManagement>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountDataManagementConnection")));

builder.Services.AddDbContext<ApplicationDbContextAppSettings>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextSummaryWidgetMetrics>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextVisitorsVsPageViewsConfig>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContextVisits>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("IntelligenceAnalyticsConnection")));

builder.Services.AddDbContext<ApplicationDbContext5>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("LogsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_U>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("UserConnection")));

builder.Services.AddDbContext<ApplicationDbContext_CreateAI>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CreateAIConnection")));

builder.Services.AddDbContext<ApplicationDbContext_ConversationDetails>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ConversationDetailsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_UserAPI>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("UserAPIConnection")));

builder.Services.AddDbContext<ApplicationDbContext_MemoryMedia>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MemoryMediaConnection")));

builder.Services.AddDbContext<ApplicationDbContext_GeneratedDocs>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GeneratedDocsConnection")));

builder.Services.AddDbContext<DbContextClass_GeneralSettings>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("GeneralSettingsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_eHumanDirectory>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("eHumanDirectoryConnection")));

builder.Services.AddDbContext<ApplicationDbContext_CreateeHuman>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CreateeHumanConnection")));

builder.Services.AddDbContext<ApplicationDbContext_CognitiveSearch>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CognitiveSearchConnection")));

builder.Services.AddDbContext<ApplicationDbContext_CreateNew>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CreateNewConnection")));

builder.Services.AddDbContext<ApplicationDbContext_FrontEndStatistics>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("FrontEndStatisticsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_Information>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("InformationConnection")));

builder.Services.AddDbContext<ApplicationDbContext_SetPlan>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SetPlanConnection")));

builder.Services.AddDbContext<ApplicationDbContext_SetNotifications>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("SetNotificationsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_Defaults>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_ChatContacts>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ChatContactsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_Conversations>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ConversationsConnection")));

builder.Services.AddDbContext<ApplicationDbContext_Profiles>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ProfilesConnection")));

builder.Services.AddDbContext<ApplicationDbContext_Messages>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MessagesConnection")));

builder.Services.AddDbContext<DbContextClass_eHumanLibrary>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<UI_NotificationsContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_ObjectLibrary>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_SelfModification>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_PerformanceMetrics>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_RegisteredKnowledge>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_MemoryManagement>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_LifecycleManagement>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DbContextClass_OperationsView>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ObjectAGIConnection")));

builder.Services.AddDbContext<DBContext_AccountHealthMonitor>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("AccountHealthMonitorConnection")));

// Register ProjectsView DbContext
builder.Services.AddDbContext<DbContextClass_CognitiveModelView>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CognitiveModelConnection")));

// Register BillingAPI DbContext
builder.Services.AddDbContext<ApplicationDbContext_BillingAPI>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("BillingConnection")));

builder.Services.AddDbContext<ApplicationDbContext_Contacts>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("ContactsConnection"),
        npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null)));

builder.Services.AddDbContext<M_MessengerDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("M_MessengerConnection");
    if (string.IsNullOrEmpty(connectionString))
    {
        builder.Services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()
            .CreateLogger("Program")
            .LogError("M_MessengerConnection string is missing or empty in appsettings.json");
        throw new InvalidOperationException("M_MessengerConnection string is missing or empty in appsettings.json");
    }
    options.UseNpgsql(connectionString);
});

builder.Services.AddDbContext<ContactManagementDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("ContactManagementConnection");
    if (string.IsNullOrEmpty(connectionString))
    {
        builder.Services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()
            .CreateLogger("Program")
            .LogError("ContactManagementConnection string is missing or empty in appsettings.json");
        throw new InvalidOperationException("ContactManagementConnection string is missing or empty in appsettings.json");
    }
    options.UseNpgsql(
        connectionString,
        npgsqlOptions => npgsqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorCodesToAdd: null));
});

// ====================== SERVICES ======================
builder.Services.AddScoped<M_IMessengerRepository, M_MessengerRepository>();

builder.Services.AddSingleton(sp =>
{
    var M_repository = sp.GetRequiredService<M_IMessengerRepository>();
    return new object();
});

// Unified CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(origin => true);
    });
});

builder.Services.AddTransient<VisualOutput>();

// Register App Settings Seeder
builder.Services.AddScoped<AppSettingsSeeder>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// Apply the unified CORS policy
app.UseCors("AllowFrontend");

// ==================== IMPORTANT: CORRECT MIDDLEWARE ORDER ====================
app.UseAuthentication();   // Must come before UseAuthorization
app.UseAuthorization();

app.UseStaticFiles();

app.MapControllers();
// ===========================================================================

// ====================== SEEDING ======================
// Unified execution context to allow deployment database auto-setup on AWS
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContextAppSettings>();
    await context.Database.EnsureCreatedAsync(); 

    var seeder = scope.ServiceProvider.GetRequiredService<AppSettingsSeeder>();
    await seeder.SeedAsync();
}

app.Run();

public class VisualOutput
{
    public void RunVisualProcess()
    {
    }
}

namespace FrontEndObjectAGI.Server.Data
{
    public class SpatialEnvironmentDbContext : DbContext
    {
        public SpatialEnvironmentDbContext(DbContextOptions<SpatialEnvironmentDbContext> options) : base(options) { }
    }
}