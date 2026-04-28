using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Backend.Modules.Identity.Infrastructure.Data;
using System.Net.Http; 

namespace Backend.Modules.Identity;

public static class IdentityModuleExtensions
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<IdentityDbContext>(options => options.UseNpgsql(connectionString));

        // Note: We don't need the local Jwt:Secret anymore!
        var jwtIssuer = configuration["Jwt:Issuer"] ?? throw new ArgumentNullException("Jwt:Issuer is missing");
        var jwtAudience = configuration["Jwt:Audience"] ?? throw new ArgumentNullException("Jwt:Audience is missing");
        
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
                    IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                    {
                        using var client = new HttpClient();
                        // In a production app, you'd want to cache this response, 
                        // but for development this inline fetch is perfect.
                        var response = client.GetStringAsync(jwksUrl).GetAwaiter().GetResult();
                        return new JsonWebKeySet(response).GetSigningKeys();
                    }
                };
            });

        services.AddAuthorization();

        return services;
    }
}