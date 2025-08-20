using GerenciadorDeNoticias.Application.Interfaces;
using GerenciadorDeNoticias.Application.Interfaces.IRepository;
using GerenciadorDeNoticias.Application.Interfaces.IServices;
using GerenciadorDeNoticias.Application.Services;
using GerenciadorDeNoticias.Infra;
using GerenciadorDeNoticias.Infra.Repository;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorDeNoticias.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // Configuração do DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
            );

            services.AddScoped<IAppDbContext>(provider => provider.GetService<AppDbContext>()!);

            // Registro dos service
            services.AddScoped<INoticiasServices, NoticiasServices>();
            services.AddScoped<ITagServices, TagServices>();

            // Registro dos Repository
            services.AddScoped<INoticiasRepository, NoticiasRepository>();
            services.AddScoped<ITagRepository, TagRepository>();

            return services;
        }
    }
}
