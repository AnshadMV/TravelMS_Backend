// ================================================================
//  SwaggerExtensions.cs
//  Path: TravelMS.WebAPI/Extensions/SwaggerExtensions.cs
// ================================================================

namespace TravelMS.WebAPI.Extensions;

using Microsoft.OpenApi.Models;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerWithAuth(
        this IServiceCollection services)
    {
        // Required for minimal APIs + controller discovery
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TravelMS API",
                Version = "v1",
                Description = "Multi-tenant Travel ERP — monolithic API"
            });

            // ── Enable [SwaggerOperation] / [SwaggerResponse] attributes ──
            options.EnableAnnotations();

            // ── JWT Bearer auth ────────────────────────────────────────────
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT access token here"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id   = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });

            // ── Fix: resolve action conflicts (e.g. same route, different verbs) ──
            options.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
        });

        return services;
    }

    public static WebApplication UseSwaggerIfDev(this WebApplication app)
    {
        // Show Swagger in ALL environments during dev; restrict in prod via env check if needed
        app.UseSwagger();

        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "TravelMS v1");
            c.RoutePrefix = "swagger";

            // Expand operations by default for easier testing
            c.DefaultModelsExpandDepth(-1);   // hide schema section clutter
            c.DisplayRequestDuration();
        });

        return app;
    }
}