using EcommerceApplication.BackgroundUseCases.JulyCutOff;
using EcommerceApplication.BackgroundUseCases.MonthlyUpdate;
using EcommerceApplication.BackgroundUseCases.NewYearReset;
using EcommerceApplication.Helpers;
using EcommerceApplication.Interfaces;
using EcommerceInfrastructure.BackgroundJobs.AnnualJob;
using EcommerceInfrastructure.BackgroundJobs.JulyJob;
using EcommerceInfrastructure.BackgroundJobs.MonthlyJob;
using EcommerceInfrastructure.Services;
using EcommercePersistence;
using EcommerceService;
using EcommerceService.Helpers;
using Hangfire;
using LMS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Runtime.Loader;

namespace LMS.Service;

class Program
{
    static void Main(string[] args)
    {
        var i = AppDomain.CurrentDomain.BaseDirectory;
        var files = Directory.GetFiles(
            i,
            "Ecommerce*.dll");

        var assemblies = files
            .Select(p => AssemblyLoadContext.Default.LoadFromAssemblyPath(p));

        var builder = WebApplication.CreateBuilder(args);

        builder.Services.RegisterAuthentication(builder.Configuration);

        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Lms", Version = "v1" });
            c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri("https://sso-sts.gjirafa.dev/connect/authorize"),
                        TokenUrl = new Uri("https://sso-sts.gjirafa.dev/connect/token"),
                        Scopes = new Dictionary<string, string> { { "life_2024_api", "LifeApi" } }
                    }
                }
            });
            c.DocumentFilter<LowercaseDocumentFilter>();
            c.OperationFilter<AuthorizeCheckOperationFilter>();
        }
);

        builder.Services.AddAdvancedDependencyInjection();

        builder.Services.Scan(p => p.FromAssemblies(assemblies)
            .AddClasses()
            .AsMatchingInterface());

        builder.Services.AddDbContext<DatabaseService>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();


        builder.Services.AddScoped<IJulyCutoffJob, JulyCutoffJob>();
        builder.Services.AddScoped<IMonthlyLeaveAllocation, MonthlyLeaveAllocation>();
        builder.Services.AddScoped<INewYearLeaveTransition, NewYearLeaveTransition>();

        builder.Services.AddScoped<IAnnualJob, AnnualJob>();
        builder.Services.AddScoped<IMonthlyJob, MonthlyJob>();
        builder.Services.AddScoped<IJulyJob, JulyJob>();

        builder.Services.Configure<MailJetOptions>(builder.Configuration.GetSection("MailJet"));

        builder.Services.AddScoped<IEmailService, EmailService>();

        // Add Hangfire services
        builder.Services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Add the processing server as IHostedService
        builder.Services.AddHangfireServer();



        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.DisplayRequestDuration();
                c.DefaultModelExpandDepth(0);
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Life Ecommerce");
                c.OAuthClientId("d8ce3b13-d539-4816-8d07-b1e4c7087fda");
                c.OAuthClientSecret("4a9db740-2460-471a-b3a1-6d86bb99b279");
                c.OAuthAppName("Life Ecommerce");
                c.OAuthUsePkce();
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            });
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();


        app.UseHangfireDashboard();

        // Schedule jobs
        var recurringJobManager = app.Services.GetService<IRecurringJobManager>();

        recurringJobManager.AddOrUpdate<IAnnualJob>("NewYearJob", job => job.ApplyNewYearTransition(), Cron.Yearly(1,1));
        recurringJobManager.AddOrUpdate<IMonthlyJob>("MonthlyJob", job => job.UpdateDefaultDaysEachMonth(), Cron.Monthly(1));
        recurringJobManager.AddOrUpdate<IJulyJob>("JulyJob", job => job.ApplyJulyCutoff(), Cron.Yearly(7,1));


        app.UseAdvancedDependencyInjection();

        app.Run();
    }
}