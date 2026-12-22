using cinemaTickets.Models;
using Microsoft.AspNetCore.Identity;

namespace cinemaTickets.Data
{
    // Creates the first administrator from the settings Admin:Email and Admin:Password.
    // They are kept outside the repository (dotnet user-secrets or environment variables).
    public static class AdminSeeder
    {
        public const string AdminRole = "Admin";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var configuration = services.GetRequiredService<IConfiguration>();
            var logger = services.GetRequiredService<ILogger<Program>>();
            var email = configuration["Admin:Email"];
            var password = configuration["Admin:Password"];

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                logger.LogWarning("Admin:Email and Admin:Password are not set, so no administrator was created. See README.md.");
                return;
            }

            var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
            if (!await roles.RoleExistsAsync(AdminRole))
            {
                Check(await roles.CreateAsync(new IdentityRole(AdminRole)));
            }

            var users = services.GetRequiredService<UserManager<ApplicationUser>>();
            var admin = await users.FindByEmailAsync(email);
            if (admin == null)
            {
                admin = new ApplicationUser { UserName = email, Email = email, FullName = "Administrator" };
                Check(await users.CreateAsync(admin, password));
            }

            if (!await users.IsInRoleAsync(admin, AdminRole))
            {
                Check(await users.AddToRoleAsync(admin, AdminRole));
            }
        }

        // For example, the password may be too short.
        private static void Check(IdentityResult result)
        {
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(string.Join(" ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
