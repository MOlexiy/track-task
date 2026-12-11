using System.Reflection;
using Microsoft.OpenApi.Models;
using TrackTask.Application.Common.Models;
using TrackTask.Domain.Common;

namespace TrackTask.Api.Extensions;

/// <summary>
/// Configures Swashbuckle / OpenAPI documentation tailored for frontend consumers.
/// </summary>
public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.EnableAnnotations();

            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TrackTask Engineering API",
                Version = "v1",
                Description = """
                    REST API contract for the **TrackTask** engineering project & task tracker.

                    ### Frontend Integration Guide
                    - **Base Path**: `/api/v1`
                    - **Authentication**: Pass a JWT token in the `Authorization: Bearer <token>` header for all protected endpoints. Click **Authorize** above to attach a token in Swagger UI.
                    - **Dates & Timestamps**: All timestamps are returned and accepted in **ISO 8601 UTC** format (e.g. `2026-06-15T17:00:00Z`).
                    - **Enums**: Serialized as camelCase/PascalCase strings (e.g. `InProgress`, `High`, `Engineer`) — never numeric codes.
                    - **Pagination**: Collection endpoints accept `page` (default `1`) and `pageSize` (default `20`, max `100`) query parameters and return a `PagedResult<T>` envelope (`items`, `page`, `pageSize`, `totalCount`, `totalPages`, `hasNextPage`, `hasPreviousPage`).
                    - **Error Format**: All `4xx` / `5xx` responses conform to **RFC 7807 Problem Details** (`application/problem+json`).
                    - **Contract Stubs**: Per specification, business-logic endpoints currently return `501 Not Implemented` while the PostgreSQL infrastructure (`GET /api/v1/health`) and data layer are fully operational.
                    """
            });

            var jwtScheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "JWT Bearer authentication header. Enter **only** your JWT token (Swagger automatically prefixes `Bearer `).",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            };

            options.AddSecurityDefinition("Bearer", jwtScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                [jwtScheme] = Array.Empty<string>()
            });

            IncludeXmlCommentsIfExists(options, Assembly.GetExecutingAssembly());
            IncludeXmlCommentsIfExists(options, typeof(PagedRequest).Assembly);
            IncludeXmlCommentsIfExists(options, typeof(BaseEntity).Assembly);
        });

        return services;
    }

    private static void IncludeXmlCommentsIfExists(
        Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions options,
        Assembly assembly)
    {
        var xmlFile = $"{assembly.GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
        }
    }
}
