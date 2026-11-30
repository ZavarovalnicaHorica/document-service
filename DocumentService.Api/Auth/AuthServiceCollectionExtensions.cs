using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace DocumentService.Api.Auth;

public static class AuthServiceCollectionExtensions
{
    public static IServiceCollection AddServiceAuth(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection(AuthOptions.SectionName);
        services.Configure<AuthOptions>(section);
        var opts = section.Get<AuthOptions>() ?? new AuthOptions();

        if (string.Equals(opts.Mode, "Disabled", StringComparison.OrdinalIgnoreCase))
        {
            services.AddAuthentication(DevAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, DevAuthHandler>(DevAuthHandler.SchemeName, _ => { });
        }
        else
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(jwt =>
                {
                    jwt.Authority = opts.Authority;
                    jwt.Audience = opts.Audience;
                    jwt.RequireHttpsMetadata = opts.RequireHttpsMetadata;
                    jwt.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = !string.IsNullOrWhiteSpace(opts.Issuer),
                        ValidIssuer = opts.Issuer,
                        ValidateAudience = !string.IsNullOrWhiteSpace(opts.Audience)
                    };
                });
        }

        services.AddAuthorization();
        return services;
    }
}