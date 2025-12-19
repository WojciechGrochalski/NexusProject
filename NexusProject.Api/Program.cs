using MediatR;
using NexusProject.Api.Extensions;
using NexusProject.Logic.Interfaces;
using NexusProject.Logic.Options;
using NexusProject.Logic.Profiles;
using NexusProject.Logic.Queries.GetCurrencyByCode;
using NexusProject.Repo.Repositories;
using NexusProject.Repo.Services;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddHttpClient<IMyHttpClient, MyHttpClient>(client =>
{
    var options = builder.Configuration.GetSection("ExternalApis:NBPService").Get<NBPServiceOptions>();

    client.BaseAddress = options.BaseUrl;
    client.Timeout = TimeSpan.FromSeconds(2);
});

builder.Services.AddControllers();
builder.Services.AddMediatR(typeof(GetCurrencyByCodeQuery).Assembly);
builder.Services.AddAutoMapper(Assembly.GetAssembly(typeof(AutoMapperProfiles)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
builder.Services.AddSingleton<ICalculationService, CalculationService>();

var app = builder.Build();


app.UseErrorHandling();

// Configure the HTTP request pipeline.

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();
