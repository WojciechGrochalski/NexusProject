using MediatR;
using NexusProject.Api.Extensions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Options;
using NexusProject.Logic.Profiles;
using NexusProject.Logic.Queries.GetCurrencyByCode;
using NexusProject.Repo.Repositories;
using NexusProject.Repo.Services;
using System.Reflection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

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

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://localhost:4200")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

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
