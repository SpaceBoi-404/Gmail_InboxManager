using Gmail_InboxManager.Application.Abstractions;
using Gmail_InboxManager.Infrastructure.Configuration;
using Gmail_InboxManager.Infrastructure.Gmail;
using Gmail_InboxManager.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

namespace Gmail_InboxManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<GmailOptions>(
            configuration.GetSection(GmailOptions.SectionName));

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Missing DefaultConnection");

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddHttpClient();
        services.AddSingleton<GmailOAuthFlow>();
        services.AddSingleton<IGmailService, GmailService>();
        services.AddScoped<IGmailAccountConnectionService, GmailAccountConnectionService>();
        services.AddScoped<IInboxSyncRepository, InboxSyncRepository>();

        return services;
    }
}
