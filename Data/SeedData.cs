using Microsoft.AspNetCore.Identity;
using gerenciador_projetos.Models;

namespace gerenciador_projetos.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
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
            new { Email = "admin@example.com", Password = "Admin@123", Role = "Admin" },
            new { Email = "editor@example.com", Password = "Editor@123", Role = "Editor" },
            new { Email = "visualizador@example.com", Password = "Visualizador@123", Role = "Visualizador" }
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

        // Seed projetos
        if (!context.Projetos.Any())
        {
            var projetos = new[]
            {
                new Projeto
                {
                    Data = new DateTime(2026, 6, 23, 15, 10, 0),
                    Cliente = "Prefeitura de São Paulo",
                    Objeto = "Contratação de Suporte Técnico Especializado em software ZABBIX",
                    Codigo = "2026-001",
                    LinkProjeto = "https://example.com/projeto1",
                    Valor = 500000m,
                    Prazo = new DateTime(2026, 8, 30, 18, 0, 0),
                    Potencial = "15 anos",
                    Aderente = true,
                    Cidade = "São Paulo",
                    UF = "SP",
                    Fonte = "Compras.gov.br",
                    Ganhamos = true,
                    PrazoDocumentacao = new DateTime(2026, 7, 15, 17, 0, 0),
                    PrazoContestacao = new DateTime(2026, 7, 20, 17, 0, 0),
                    PrazoResposta = new DateTime(2026, 7, 25, 17, 0, 0),
                    DataAssinatura = new DateTime(2026, 8, 25, 17, 0, 0),
                    Observacoes = "Projeto prioritário. Cliente solicitou integração com sistemas legados.",
                    CriadoPor = "editor@example.com"
                }
            };

            context.Projetos.AddRange(projetos);
            await context.SaveChangesAsync();
        }
    }
}
