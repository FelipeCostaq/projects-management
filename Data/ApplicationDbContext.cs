using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using gerenciador_projetos.Models;

namespace gerenciador_projetos.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Projeto> Projetos { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<NotificacaoPrazoLog> NotificacaoPrazoLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Seed roles
        var editorRoleId = "editor-role-id";
        var visualizadorRoleId = "visualizador-role-id";

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Id = editorRoleId,
                Name = "Editor",
                NormalizedName = "EDITOR"
            },
            new IdentityRole
            {
                Id = visualizadorRoleId,
                Name = "Visualizador",
                NormalizedName = "VISUALIZADOR"
            }
        );
    }
}
