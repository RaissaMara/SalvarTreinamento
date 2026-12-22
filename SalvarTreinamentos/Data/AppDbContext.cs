using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalvarTreinamentos.Models;

namespace SalvarTreinamentos.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Usuario>(options)
{
    public DbSet<Profissional> Profissionais => Set<Profissional>();
    public DbSet<Servico> Servicos => Set<Servico>();
    public DbSet<Solicitacao> Solicitacoes => Set<Solicitacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Profissional>(b =>
        {
            b.Property(p => p.Nome).HasMaxLength(120).IsRequired();
            b.Property(p => p.Email).HasMaxLength(160).IsRequired();
            b.Property(p => p.Telefone).HasMaxLength(30).IsRequired();
            b.Property(p => p.Cidade).HasMaxLength(110).IsRequired();
            b.Property(p => p.Profissao).HasMaxLength(90).IsRequired();
            b.Property(p => p.RegistroProfissional).HasMaxLength(80);
            b.Property(p => p.Mensagem).HasMaxLength(500);
        });
        modelBuilder.Entity<Solicitacao>(b =>
        {
            b.Property(p => p.Nome).HasMaxLength(120).IsRequired();
            b.Property(p => p.Email).HasMaxLength(160).IsRequired();
            b.Property(p => p.Telefone).HasMaxLength(30).IsRequired();
            b.Property(p => p.Cidade).HasMaxLength(110).IsRequired();
            b.Property(p => p.Mensagem).HasMaxLength(500);
            b.Property(p => p.Status).HasMaxLength(30).IsRequired();
            b.HasOne(p => p.Servico).WithMany().HasForeignKey(p => p.ServicoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Servico>().HasData(
            new Servico { Id = 1, Nome = "Cuidador domiciliar", Descricao = "Acompanhamento e apoio nas atividades diarias." },
            new Servico { Id = 2, Nome = "Equipe medica", Descricao = "Solicitacao de avaliacao por profissionais habilitados." },
            new Servico { Id = 3, Nome = "Tecnico de enfermagem", Descricao = "Assistencia de enfermagem quando indicada." },
            new Servico { Id = 4, Nome = "Home care", Descricao = "Apoio domiciliar conforme necessidade." },
            new Servico { Id = 5, Nome = "Curativo em domicilio", Descricao = "Avaliacao e curativos por profissionais habilitados." },
            new Servico { Id = 6, Nome = "Medicacao em domicilio", Descricao = "Administracao quando prescrita e indicada." },
            new Servico { Id = 7, Nome = "Acompanhamento hospitalar", Descricao = "Companhia e apoio durante internacao." }
        );
    }
}
