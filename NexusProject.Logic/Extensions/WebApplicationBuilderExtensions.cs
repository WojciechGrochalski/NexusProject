using FluentValidation;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NexusProject.Logic.Commands.CalculateCurrency;
using NexusProject.Logic.Consts;
using NexusProject.Logic.Seeds;
using NexusProject.Logic.Validators;
using Serilog;
using System.Text.Json.Serialization;

namespace NexusProject.Logic.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static void AddFluentValidators(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IValidator<CalculateCurrencyCommand>, CalculateCurrencyCommandValidator>();
    }

    public static void AddCQRS(this WebApplicationBuilder builder, string myAllowSpecificOrigins)
    {
        builder.Services.AddCors(options =>
        {
            options.AddPolicy(name: myAllowSpecificOrigins,
                              policy =>
                              {
                                  policy.WithOrigins("http://localhost:4200")
                                        .AllowAnyHeader()
                                        .AllowAnyMethod();
                              });
        });
    }


    public static void AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });
    }


    public static void AddSerilog(this WebApplicationBuilder builder)
    {
        builder.Logging.ClearProviders();

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateLogger();

        builder.Host.UseSerilog();
    }

    public static void UseRecurringJobs(this WebApplication app)
    {
        var recurringJobManager = app.Services.GetRequiredService<IRecurringJobManager>();
        var backgroundJobClient = app.Services.GetRequiredService<IBackgroundJobClient>();

        backgroundJobClient.Enqueue<SeedDb>(service => service.UpdateDbWithDataRange(DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-20)), DateOnly.FromDateTime(DateTime.UtcNow), ConstValues.NbpApiName));

        recurringJobManager.AddOrUpdate<SeedDb>(
            "currency-daily-update",
            service => service.UpdateDbWithDataFromDay(DateOnly.FromDateTime(DateTime.UtcNow), ConstValues.NbpApiName),
            Cron.Daily(09, 00)
        );
    }
}
