using Microsoft.EntityFrameworkCore;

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
        services.AddDbContext<SqliteDbContext>(opt => opt.UseSqlite(stringConnection));
        // services.AddSingleton<IStorage>(new SqliteStorage(stringConnection));
        services.AddScoped<IPaginationStorage, SqlitePaginationEfStorage>();
        services.AddScoped<IInitializer, SqliteEfFakerInitializer>();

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