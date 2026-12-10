using BancoAula.API.Data;

using Banco_Aula.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.API.Services;

public class ContaService
{
    private readonly BancoContext _context;

    public ContaService(BancoContext context)
    {
        _context = context;
    }

    public async Task<List<Conta>> ListarAsync()
    {
        return await _context.Contas.ToListAsync();
    }

    public async Task<Conta?> BuscarPorIdAsync(int id)
    {
        return await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Conta> CriarAsync(Conta conta)
    {
        if (conta.Saldo < 0)
        {
            throw new ArgumentException("Saldo inicial não pode ser negativo.");
        }

        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
        return conta;
    }

    public async Task<Conta?> DepositarAsync(int id, decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("Valor de depósito deve ser maior que zero.");
        }

        var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);
        if (conta == null)
        {
            return null;
        }

        conta.Saldo += valor;
        await _context.SaveChangesAsync();
        return conta;
    }

    public async Task<Conta?> SacarAsync(int id, decimal valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("Valor de saque deve ser maior que zero.");
        }

        var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == id);
        if (conta == null)
        {
            return null;
        }

        if (conta.Saldo < valor)
        {
            throw new InvalidOperationException("Saldo insuficiente.");
        }

        conta.Saldo -= valor;
        await _context.SaveChangesAsync();
        return conta;
    }
}