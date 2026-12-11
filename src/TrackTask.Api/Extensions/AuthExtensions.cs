using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace TrackTask.Api.Extensions;

/// <summary>
/// Registers the JWT Bearer authentication contract.
/// Token issuance/identity management is intentionally out of scope; this defines
/// the security scheme expected by the API and documented in OpenAPI.
/// </summary>
public static class AuthExtensions
{
    public static IServiceCollection AddJwtAuthContract(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var issuer = configuration["Jwt:Issuer"] ?? "https://auth.engtrack.local";
        var audience = configuration["Jwt:Audience"] ?? "tracktask-api";
        var signingKey = configuration["Jwt:SigningKey"]
            ?? "REPLACE_WITH_AT_LEAST_32_CHARS_DEV_SECRET_KEY_FOR_CONTRACT";

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
            });

        services.AddAuthorization();

        return services;
    }
}
