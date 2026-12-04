using Microsoft.EntityFrameworkCore;

namespace BancoAula.API
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options) : base(options)
        {
        }

        public DbSet<Cliente> clientes { get; set; } = null!;
        public DbSet<Agencia> Agencias { get; set; } = null!;
        public DbSet<Conta> Contas { get; set; } = null!;
        public DbSet<Transacao> Transacoes { get; set; } = null!;
        public DbSet<Emprestimo> Emprestimos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>().Property(c => c.Nome).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Conta>().Property(c => c.Saldo).HasPrecision(12, 2);
            modelBuilder.Entity<Conta>().HasIndex(c => c.Numero).IsUnique();
            modelBuilder.Entity<Conta>().HasOne(c => c.Cliente).WithMany(c => c.Contas).HasForeignKey(c => c.ClienteId);
            modelBuilder.Entity<Emprestimo>().Property(e => e.ValorSolicitado).HasPrecision(12, 2);
            modelBuilder.Entity<Emprestimo>().Property(e => e.TaxaJurosMensal).HasPrecision(10, 2);
            modelBuilder.Entity<Agencia>().HasData(
                new Agencia { Id = 1, Nome = " Centro", Cidade = "Campo Grande" },
                new Agencia { Id = 2, Nome = "Moreninha", Cidade = "Campo Grande" }
            );
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { ClienteId = 1, Nome = "João Silva", Cpf = "11111111111", Cidade = "Campo Grande" },
                new Cliente { ClienteId = 2, Nome = "Maria Oliveira", Cpf = "222222222222", Cidade = "Moreninha" }
            );
        }
    }
}