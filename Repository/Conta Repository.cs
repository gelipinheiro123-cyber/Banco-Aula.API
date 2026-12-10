using BancoAula.API.Data;
using Banco_Aula.API.Models;
using Microsoft.EntityFrameworkCore;                                                                 

public class ContaRepository
{
    private readonly BancoContext _context;

    public ContaRepository(BancoContext context)
    {
        _context = context;
    }

    public List<Conta> ListarTodos()
    {
        return _context.Contas
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .ToList();
    }

    public Conta? BuscarPorId(int id)
    {
        return _context.Contas
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .FirstOrDefault(c => c.Id == id);
    }

    public bool ExisteNumero(string numero)
    {
        return _context.Contas.Any(c => c.Numero == numero);
    }

    public void Adicionar(Conta conta)
    {
        _context.Contas.Add(conta);
        _context.SaveChanges();
    }

    public void Atualizar(Conta conta)
    {
        _context.Contas.Update(conta);
        _context.SaveChanges();
    }

    public void Remover(Conta conta)
    {
        _context.Contas.Remove(conta);
        _context.SaveChanges();
    }
}