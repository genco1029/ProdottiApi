using Asp.Versioning;
using ProdottiApi.Interfaces;
using ProdottiApi.Middleware;
using ProdottiApi.Models;
using ProdottiApi.Services;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProdottiApi.Extensions;

public static class ServicesHandler
{
    public static void RegisterServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddApiVersioning(opt =>
        {
            opt.DefaultApiVersion =
                new ApiVersion(1, 0);
            opt.AssumeDefaultVersionWhenUnspecified
                = true;
            opt.ReportApiVersions = true;
            opt.ApiVersionReader =
                ApiVersionReader.Combine(
                    new UrlSegmentApiVersionReader(),
                    new HeaderApiVersionReader(
                        "X-Api-Version"));
        }).AddApiExplorer(opt =>
        {
            opt.GroupNameFormat = "'v'VVV";
            opt.SubstituteApiVersionInUrl = true;
        });
        //builder.Services.AddTransient<ICategoryService, null > ();
        builder.Services.AddSingleton<IProdottoService, ProdottoService>();

        //builder.Services.AddHostedService<RuntimeChecker>();
        builder.Services.
            AddOptions<ApiSettings>()
            .BindConfiguration("ApiSettings")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddControllers()
        .AddJsonOptions(opt =>
        {
            opt.JsonSerializerOptions
                .PropertyNamingPolicy =
                JsonNamingPolicy.CamelCase;
            opt.JsonSerializerOptions
                .DefaultIgnoreCondition =
                JsonIgnoreCondition
                .WhenWritingNull;
        });
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new()
            {
                Title = "ProdottiApi",
                Version = "v1",
                Description = "Versione stabile"
            });
            c.SwaggerDoc("v2", new()
            {
                Title = "ProdottiApi",
                Version = "v2",
                Description = "Formato esteso"
            });

            var xmlFile = $"{System.Reflection
                .Assembly.GetExecutingAssembly()
                .GetName().Name}.xml";
            c.IncludeXmlComments(Path.Combine(
                AppContext.BaseDirectory, xmlFile));
        });
    }
}
