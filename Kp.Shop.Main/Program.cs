using System.Text;
using System.Text.Json.Serialization;
using Kp.Shop.Loyalty;
using Kp.Shop.Loyalty.Services;
using Kp.Shop.Loyalty.Services.Implementations;
using Kp.Shop.Main.Utilities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

namespace Kp.Shop.Main;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Host.UseSerilog((context, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .WriteTo.Console(new CustomJsonLogFormatter());
        });

        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService("shop")
                .AddAttributes([
                    new KeyValuePair<string, object>("env", CustomJsonLogFormatter.ConvertToFriendlyEnvName(Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"))
                ])
                .AddProcessRuntimeDetector()
                .AddHostDetector())
            .WithTracing(tracing => tracing
                .AddSource("shop")
                .AddAspNetCoreInstrumentation(tracingFilter =>
                    tracingFilter.Filter = context => !context.Request.Path.StartsWithSegments("/healthz")
                                                      && !context.Request.Path.StartsWithSegments("/metrics")
                )
                .AddOtlpExporter())
            .WithMetrics(metrics => metrics
                .AddMeter("shop")
                .AddAspNetCoreInstrumentation()
                .AddProcessInstrumentation()
                .AddRuntimeInstrumentation()
                .AddPrometheusExporter());

        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetRequiredSection("TokenSecret").Get<string>()!))
                };
            });

        builder.Services.AddControllers(options =>
            {
                options.Conventions.Add(new RouteTokenTransformerConvention(new LowercaseParameterTransformer()));
            })
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
            });

        builder.Services.AddHealthChecks();
        builder.Services.AddOpenApi();

        builder.Services.AddAuthorization();

        builder.Services.AddLoyaltyModule(builder.Configuration);

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/healthz").DisableHttpMetrics();
        app.MapPrometheusScrapingEndpoint().DisableHttpMetrics();

        app.MapControllers();

        app.Run();
    }
}