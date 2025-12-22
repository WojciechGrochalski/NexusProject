using FluentValidation.AspNetCore;
using Hangfire;
using Hangfire.PostgreSql;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NexusProject.Api.Extensions;
using NexusProject.Logic.Exceptions;
using NexusProject.Logic.Extensions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Options;
using NexusProject.Logic.Profiles;
using NexusProject.Logic.Queries.GetConfiguration;
using NexusProject.Logic.Seeds;
using NexusProject.Repo;
using NexusProject.Repo.Repositories;
using NexusProject.Repo.Services;
using Serilog;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

builder.Services.AddDbContext<NexusDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHangfire(config =>
{
    string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new GlobalException("Brak ciągu połączenia 'HangfireConnection'.");

    config.UsePostgreSqlStorage(options =>
    {
        options.UseNpgsqlConnection(connectionString);

    });
});

builder.Services.AddHangfireServer();
builder.AddFluentValidators();

builder.Services.Configure<ServiceOptions>(
    builder.Configuration.GetSection("Configuration")
);

builder.Services.AddHttpClient();

builder.Services.AddControllers();
builder.Services.AddMediatR(typeof(GetConfigurationQuery).Assembly);
builder.Services.AddAutoMapper(Assembly.GetAssembly(typeof(AutoMapperProfiles)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<SeedDb>();
builder.Services.AddScoped<ICurrencyNbpRepository, CurrencyNbpRepository>();
builder.Services.AddScoped<IRatesRepository, RatesRepository>();
builder.Services.AddScoped<INbpCurrencyHttpRepository, NbpCurrencyHttpRepository>();
builder.Services.AddScoped<IMyHttpClient, MyHttpClient>();
builder.Services.AddSingleton<ICalculationService, CalculationService>();

builder.AddCQRS(MyAllowSpecificOrigins);
builder.AddServices();

builder.AddSerilog();


var app = builder.Build();

app.UseRecurringJobs();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NexusDbContext>();
    db.Database.Migrate();
}

app.UseSerilogRequestLogging();
app.UseErrorHandling();

// Configure the HTTP request pipeline.
app.UseCors(MyAllowSpecificOrigins);

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
