namespace MailSherlock.API.Extensions;

public static class AppServiceExtension
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Configure BrazeOptions from the configuration
        services.Configure<BrazeOptions>(configuration.GetSection("Braze"));

        // Register the BrazeClient with the configured options
        services.AddHttpClient<IBrazeClient, BrazeClient>((serviceProvider, client) =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<BrazeOptions>>()
                .Value;

            client.BaseAddress = new Uri(options.BaseUrl);

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
        });

        // Responsible for registering application services
        AppServiceRegister(services);

        return services;
    }

    private static void AppServiceRegister(IServiceCollection services)
    {
        services.AddScoped<ISegmentService, SegmentService>();
    }
}
