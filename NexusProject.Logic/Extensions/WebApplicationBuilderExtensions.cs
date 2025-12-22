using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using NexusProject.Logic.Commands.CalculateCurrency;
using NexusProject.Logic.Validators;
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
}
