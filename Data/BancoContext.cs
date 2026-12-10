using Banco_Aula.API.Models; 
using Banco_Aula.API.Models.Credito;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.API.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options)
    {
    }

    public DbSet<Agencia> Agencias { get; set; } = null!;
    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<Conta> Contas { get; set; } = null!;
    public DbSet<Transacao> Transacoes { get; set; } = null!;
    public DbSet<Emprestimo> Emprestimos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.Cpf).IsUnique();
        });

        modelBuilder.Entity<Conta>(entity =>
        {
            entity.Property(c => c.Saldo).HasPrecision(12, 2);
            entity.Property(c => c.Tipo).HasConversion<string>();
            entity.HasIndex(c => c.Numero).IsUnique();
            entity.HasOne(c => c.Cliente)
                  .WithMany(cl => cl.Contas)
                  .HasForeignKey(c => c.ClienteId);
        });

        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.Property(t => t.Valor).HasPrecision(12, 2);
            entity.Property(t => t.Tipo).HasConversion<string>();
        });

        modelBuilder.Entity<Emprestimo>(entity =>
        {
            entity.Property(e => e.ValorSolicitado).HasPrecision(12, 2);
            entity.Property(e => e.TaxaJurosMensal).HasPrecision(10, 4);
            entity.Property(e => e.Status).HasConversion<string>();
        });

        modelBuilder.Entity<Agencia>().HasData(
            new Agencia { Id = 1, Nome = "Centro", Cidade = "Campo Grande" },
            new Agencia { Id = 2, Nome = "Moreninha", Cidade = "Campo Grande" }
        );

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente {Id = 1, Nome = "João", Cpf = "11111111111", Cidade = "Campo Grande" },
            new Cliente {Id = 2, Nome = "Maria", Cpf = "22222222222", Cidade = "Moreninha" }
        );
    foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
    {
        relationship.DeleteBehavior = DeleteBehavior.Restrict;
    }
    }
}