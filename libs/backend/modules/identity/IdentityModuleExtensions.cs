using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Backend.Modules.Identity.Infrastructure.Data;
namespace Backend.Modules.Identity;

public static class IdentityModuleExtensions
{
    private static readonly HttpClient HttpClient = new();

    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<IdentityDbContext>(options => options.UseNpgsql(connectionString));

        // Note: We don't need the local Jwt:Secret anymore!
        var jwtIssuer = configuration["Jwt:Issuer"] ?? throw new InvalidOperationException("Jwt:Issuer is missing");
        var jwtAudience = configuration["Jwt:Audience"] ?? throw new InvalidOperationException("Jwt:Audience is missing");

        // This is the standard Supabase endpoint for public keys
        var jwksUrl = $"{jwtIssuer}/.well-known/jwks.json";

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,

                    ValidateAudience = true,
                    ValidAudience = jwtAudience,

                    ValidateLifetime = true,

                    // We tell .NET to fetch the public keys from Supabase dynamically
                    IssuerSigningKeyResolver = (_, _, _, _) =>
                    {
                        // In a production app, you'd want to cache this response, 
                        // but for development this inline fetch is perfect.
                        var response = HttpClient.GetStringAsync(jwksUrl).GetAwaiter().GetResult();
                        return new JsonWebKeySet(response).GetSigningKeys();
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}