using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pharmacy.Application.Interfaces;
using Pharmacy.Infrastructure.BackgroundServices;
using Pharmacy.Infrastructure.Data;
using Pharmacy.Infrastructure.Geocoding;
using Pharmacy.Infrastructure.Identity;
using Pharmacy.Infrastructure.Telegram;

namespace Pharmacy.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PharmacyDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPharmacyDbContext>(sp => sp.GetRequiredService<PharmacyDbContext>());

        services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<PharmacyDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddScoped<IIdentityService, IdentityService>();

        services.AddHttpClient<IGeocodingService, NominatimGeocodingService>(client =>
        {
            client.DefaultRequestHeaders.UserAgent.ParseAdd("PharmacyApp/1.0");
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        services.AddScoped<ITelegramNotificationService, StubTelegramNotificationService>();
        services.AddHostedService<NotifyUsersBackgroundService>();

        return services;
    }
}
