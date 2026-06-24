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
        var roles = new[] { "Editor", "Visualizador" };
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
                    Data = new DateTime(2026, 6, 23),
                    Cliente = "Prefeitura de São Paulo",
                    Objeto = "Contratação de Suporte Técnico Especializado em software ZABBIX",
                    Codigo = "2026-001",
                    LinkProjeto = "https://example.com/projeto1",
                    Valor = 500000m,
                    Prazo = new DateTime(2026, 8, 30),
                    Potencial = "15 anos",
                    Aderente = true,
                    Cidade = "São Paulo",
                    UF = "SP",
                    Fonte = "Compras.gov.br",
                    Ganhamos = true,
                    PrazoDocumentacao = new DateTime(2026, 7, 15),
                    PrazoContestacao = new DateTime(2026, 7, 20),
                    PrazoResposta = new DateTime(2026, 7, 25),
                    DataAssinatura = new DateTime(2026, 9, 1),
                    Observacoes = "Projeto prioritário. Cliente solicitou integração com sistemas legados.",
                    CriadoPor = "editor@example.com"
                },
                new Projeto
                {
                    Data = new DateTime(2026, 6, 20),
                    Cliente = "Caixa Econômica Federal",
                    Objeto = "Desenvolvimento de Portal de Gestão de Investimentos",
                    Codigo = "2026-002",
                    LinkProjeto = "https://example.com/projeto2",
                    Valor = 1200000m,
                    Prazo = new DateTime(2026, 12, 31),
                    Potencial = "10 anos",
                    Aderente = true,
                    Cidade = "Brasília",
                    UF = "DF",
                    Fonte = "Licitações da União",
                    Ganhamos = false,
                    PrazoDocumentacao = new DateTime(2026, 7, 10),
                    PrazoContestacao = new DateTime(2026, 7, 18),
                    PrazoResposta = new DateTime(2026, 7, 22),
                    DataAssinatura = new DateTime(2027, 1, 15),
                    Observacoes = "Em disputa com outras 3 empresas. Proposta foi submetida.",
                    CriadoPor = "editor@example.com"
                },
                new Projeto
                {
                    Data = new DateTime(2026, 6, 15),
                    Cliente = "Banco do Brasil",
                    Objeto = "Consultoria em Transformação Digital e Modernização de Infraestrutura",
                    Codigo = "2026-003",
                    LinkProjeto = null,
                    Valor = 800000m,
                    Prazo = new DateTime(2026, 9, 30),
                    Potencial = "5 anos",
                    Aderente = false,
                    Cidade = "Rio de Janeiro",
                    UF = "RJ",
                    Fonte = "Contato Direto",
                    Ganhamos = false,
                    PrazoDocumentacao = new DateTime(2026, 7, 5),
                    PrazoContestacao = new DateTime(2026, 7, 12),
                    PrazoResposta = new DateTime(2026, 7, 19),
                    DataAssinatura = new DateTime(2026, 10, 10),
                    Observacoes = "Cliente prefere soluções open-source. Nosso preço está acima do esperado.",
                    CriadoPor = "editor@example.com"
                },
                new Projeto
                {
                    Data = new DateTime(2026, 6, 10),
                    Cliente = "Sebrae",
                    Objeto = "Plataforma de E-learning para PMEs",
                    Codigo = "2026-004",
                    LinkProjeto = "https://example.com/projeto4",
                    Valor = 350000m,
                    Prazo = new DateTime(2026, 10, 31),
                    Potencial = "3 anos",
                    Aderente = true,
                    Cidade = "Brasília",
                    UF = "DF",
                    Fonte = "Edital Público",
                    Ganhamos = true,
                    PrazoDocumentacao = new DateTime(2026, 7, 1),
                    PrazoContestacao = new DateTime(2026, 7, 8),
                    PrazoResposta = new DateTime(2026, 7, 15),
                    DataAssinatura = new DateTime(2026, 11, 5),
                    Observacoes = "Projeto aprovado! Iniciamos desenvolvimento em julho.",
                    CriadoPor = "editor@example.com"
                },
                new Projeto
                {
                    Data = new DateTime(2026, 6, 5),
                    Cliente = "INSS",
                    Objeto = "Manutenção e Suporte de Sistemas Legados",
                    Codigo = "2026-005",
                    LinkProjeto = "https://example.com/projeto5",
                    Valor = 2500000m,
                    Prazo = new DateTime(2027, 06, 30),
                    Potencial = "20 anos",
                    Aderente = true,
                    Cidade = "Brasília",
                    UF = "DF",
                    Fonte = "Compras.gov.br",
                    Ganhamos = true,
                    PrazoDocumentacao = new DateTime(2026, 6, 25),
                    PrazoContestacao = new DateTime(2026, 7, 2),
                    PrazoResposta = new DateTime(2026, 7, 9),
                    DataAssinatura = new DateTime(2026, 7, 20),
                    Observacoes = "Contrato de 2 anos. Maior projeto do semestre. Excelente margem de lucro.",
                    CriadoPor = "editor@example.com"
                }
            };

            context.Projetos.AddRange(projetos);
            await context.SaveChangesAsync();
        }
    }
}
