using IdentityStore.Api.Domain;
using Microsoft.AspNetCore.Identity;

namespace IdentityStore.Api.Api.Services
{
    /// <summary>
    /// Seeds the in-memory database with two confirmed users for the end-to-end tests of the Angular front ends:
    /// admin@identitystore.test (password Admin123!, in the Identity role Admin, which the access token carries as a "role" claim)
    /// and user@identitystore.test (password User123!, no role). Runs in Development only.
    /// </summary>
    public class DevelopmentSeeder : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IHostEnvironment _environment;

        public DevelopmentSeeder(IServiceProvider serviceProvider, IHostEnvironment environment)
        {
            _serviceProvider = serviceProvider;
            _environment = environment;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (!_environment.IsDevelopment())
            {
                return;
            }

            using var scope = _serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationIdentityUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<string>>>();
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole<string>("Admin") { Id = Guid.NewGuid().ToString() });
            }

            await EnsureUser(userManager, "admin@identitystore.test", "Admin123!", "Admin");
            await EnsureUser(userManager, "user@identitystore.test", "User123!", null);
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        private static async Task EnsureUser(UserManager<ApplicationIdentityUser> userManager, string email, string password, string? role)
        {
            if (await userManager.FindByEmailAsync(email) is not null)
            {
                return;
            }

            var user = new ApplicationIdentityUser { Id = Guid.NewGuid().ToString(), UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            if (role is not null)
            {
                await userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
