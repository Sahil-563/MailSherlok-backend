namespace MailSherlock.Data.Extensions;

public static class DataServiceExtensions
{
    public static IServiceCollection AddDataServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("AppDatabase")));

        DataServiceRegister(services);
        return services;
    }
    private static void DataServiceRegister(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ISegmentRepository, SegmentRepository>();
    }

}