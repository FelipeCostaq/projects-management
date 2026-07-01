using Microsoft.AspNetCore.Identity;
using gerenciador_projetos.Models;
using DotNetEnv;

namespace gerenciador_projetos.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        if (File.Exists(".env"))
        {
            DotNetEnv.Env.Load();
        }

        var password = Environment.GetEnvironmentVariable("ADMIN_USER_PASSWORD")?.Trim();

        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        // Seed roles
        var roles = new[] { "Admin", "Editor", "Visualizador" };
        
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Seed users
        var users = new[]
        {
            new { Email = "felipe.siqueira@timeware.com.br", Password = password, Role = "Admin" },
        };

        foreach (var userData in users)
        {
            var user = await userManager.FindByEmailAsync(userData.Email);
            if (user == null)
            {
                user = new IdentityUser { UserName = userData.Email, Email = userData.Email };
                var result = await userManager.CreateAsync(user, userData.Password);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, userData.Role);
                }
            }
        }
    }
}
