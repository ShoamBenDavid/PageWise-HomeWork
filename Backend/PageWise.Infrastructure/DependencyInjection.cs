using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PageWise.Core.Interfaces;
using PageWise.Infrastructure.Data;
using PageWise.Infrastructure.Repositories;
using PageWise.Infrastructure.Services;

namespace PageWise.Infrastructure;

/// <summary>
/// Extension methods for configuring Infrastructure layer services
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Register DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            // Use in-memory database for development/demo
            services.AddDbContext<PageWiseDbContext>(options =>
                options.UseInMemoryDatabase("PageWiseDb"));
        }
        else
        {
            services.AddDbContext<PageWiseDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        // Register repositories
        services.AddScoped<IBlogPostRepository, BlogPostRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Register services
        services.AddScoped<IBlogService, BlogService>();

        return services;
    }
}

