using Microsoft.AspNetCore.Identity;

namespace YumBlazor.Data
{
    public static class IdentityDataSeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(IdentityDataSeeder));

            foreach (var roleName in new[] { ApplicationRoles.Admin, ApplicationRoles.User })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    throw new InvalidOperationException($"The '{roleName}' role is missing. Apply the pending Entity Framework migrations before starting the application.");
                }
            }

            var adminEmail = configuration["Identity:BootstrapAdmin:Email"];
            var adminPassword = configuration["Identity:BootstrapAdmin:Password"];
            if (string.IsNullOrWhiteSpace(adminEmail) && string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning("No bootstrap administrator configured. Set Identity:BootstrapAdmin:Email and Identity:BootstrapAdmin:Password using User Secrets or environment variables.");
                return;
            }

            if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException("Both Identity:BootstrapAdmin:Email and Identity:BootstrapAdmin:Password must be configured to seed the administrator.");
            }

            var admin = await userManager.FindByEmailAsync(adminEmail);
            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var userResult = await userManager.CreateAsync(admin, adminPassword);
                if (!userResult.Succeeded)
                {
                    throw new InvalidOperationException($"Unable to create bootstrap administrator: {string.Join(", ", userResult.Errors.Select(error => error.Description))}");
                }
            }

            if (!await userManager.IsInRoleAsync(admin, ApplicationRoles.Admin))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, ApplicationRoles.Admin);
                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException($"Unable to assign the administrator role: {string.Join(", ", roleResult.Errors.Select(error => error.Description))}");
                }
            }
        }
    }
}
