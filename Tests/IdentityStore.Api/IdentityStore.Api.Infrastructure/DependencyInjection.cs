using IdentityStore.Api.Domain.Common.Interfaces;
using IdentityStore.Api.Domain.Repositories;
using IdentityStore.Api.Domain.Repositories.Notes;
using IdentityStore.Api.Infrastructure.Persistence;
using IdentityStore.Api.Infrastructure.Repositories;
using IdentityStore.Api.Infrastructure.Repositories.Notes;
using Intent.RoslynWeaver.Attributes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

[assembly: DefaultIntentManaged(Mode.Fully)]
[assembly: IntentTemplate("Intent.Infrastructure.DependencyInjection.DependencyInjection", Version = "1.0")]

namespace IdentityStore.Api.Infrastructure
{
    public static class DependencyInjection
    {
        [IntentMerge]
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>((sp, options) =>
            {
                options.UseInMemoryDatabase("DefaultConnection");
                options.UseLazyLoadingProxies();
            });
            services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<ApplicationDbContext>());
            services.AddTransient<IApplicationIdentityUserRepository, ApplicationIdentityUserRepository>();
            services.AddTransient<INoteRepository, NoteRepository>();
            return services;
        }
    }
}