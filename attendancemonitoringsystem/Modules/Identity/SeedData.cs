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
            var testUsers = new[] { ("student001@ABC.com", "Student"), ("tutor001@ABC.com", "Tutor") }; //assigning roles for role aware access 

            foreach (var (email, role) in testUsers)
            {
                //check if role exists, if not create it
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
                //assign role to existing user 
                    var user = await users.FindByEmailAsync(email);
                    if (user !=null && !await users.IsInRoleAsync(user, role))
                    {
                        await users.AddToRoleAsync(user, role);
                    }
                }
            }
        }
    }

