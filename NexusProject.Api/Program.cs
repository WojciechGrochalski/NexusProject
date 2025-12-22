using FluentValidation.AspNetCore;
using MediatR;
using NexusProject.Api.Extensions;
using NexusProject.Logic.Extensions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Options;
using NexusProject.Logic.Profiles;
using NexusProject.Logic.Queries.GetCurrencyByCode;
using NexusProject.Repo.Repositories;
using NexusProject.Repo.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";


builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

builder.AddFluentValidators();

builder.Services.Configure<ServiceOptions>(
    builder.Configuration.GetSection("Configuration")
);

builder.Services.AddHttpClient();

builder.Services.AddControllers();
builder.Services.AddMediatR(typeof(GetCurrencyByCodeQuery).Assembly);
builder.Services.AddAutoMapper(Assembly.GetAssembly(typeof(AutoMapperProfiles)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<INbpCurrencyRepository, NbpCurrencyRepository>();
builder.Services.AddScoped<IMyHttpClient, MyHttpClient>();
builder.Services.AddSingleton<ICalculationService, CalculationService>();

builder.AddCQRS(MyAllowSpecificOrigins);
builder.AddServices();


var app = builder.Build();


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
