using Microsoft.AspNetCore.Identity;

namespace attendancemonitoringsystem.Modules.Identity
{
    public static class SeedData
    {
        public static async Task SeedRolesAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var testUsers = new[] { ("student001@ABC.com", "Student"), ("tutor001@ABC.com", "Tutor") };

            foreach (var (email, role) in testUsers)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
                    var user = await users.FindByEmailAsync(email);
                    if (user !=null && !await users.IsInRoleAsync(user, role))
                    {
                        await users.AddToRoleAsync(user, role);
                    }
                }
            }
        }
    }

