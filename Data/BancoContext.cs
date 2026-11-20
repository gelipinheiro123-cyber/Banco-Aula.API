using Microsoft.EntityFrameworkCore;

namespace BancoAula.API
{
public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options)
    {
    }
public DbSet<cliente> Clientes { get; set; } = null!;
public DbSet<Agencia> Agencias { get; set; } = null!;
public DbSet<Conta> Contas { get; set; } = null!;
public DbSet<Transacao> Transacoes { get; set; } = null!;
public DbSet<emprestimo> Emprestimos { get; set; } = null!;
protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
    modelBuilder.Entity<cliente>().Property(c => c.Nome).IsRequired().HasMaxLength(100);
    modelBuilder.Entity<Conta>().Property(c => c.Saldo).HasPrecision(12,2);
    modelBuilder.Entity<Conta>().HasIndex(c => c.Numero).IsUnique();
    modelBuilder.Entity<Conta>().HasOne(c => c.Cliente).WithMany(c => c.Contas).HasForeignKey(c => c.ClienteId); 
    }
}
}