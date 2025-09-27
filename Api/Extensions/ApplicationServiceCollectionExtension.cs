public static class ApplicationServiceCollectionExtension
{
    public static IServiceCollection AddServiceCollection
    (this IServiceCollection services, ConfigurationManager configuration)
    {
        services.AddOpenApi();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddControllers();
        var stringConnection = configuration.GetConnectionString("SqliteStringConnection");
        services.AddSingleton<IStorage>(new SqliteStorage(stringConnection));

        services.AddCors(opt =>
        opt.AddPolicy("CorsPolisy", polisy =>
        {
            polisy.AllowAnyMethod()
            .AllowAnyHeader()
            .WithOrigins(configuration["client"]);
        })
        );
        return services;
    }
}