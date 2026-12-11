using BancoAula.API.Data;
using BancoAula.API.Services;
using Banco_Aula.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.API.Services;

public class MovimentacaoService
{
    private readonly BancoContext _context;

    public MovimentacaoService(BancoContext context)
    {
        _context = context;
    }

    // 1. DEPÓSITO
    public async Task<Conta> DepositarAsync(int contaId, decimal valor, string? descricao = null)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor do depósito deve ser maior que zero.");

        var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == contaId);
        if (conta == null)
            throw new KeyNotFoundException("Conta não encontrada.");

        if (!conta.Ativa)
            throw new InvalidOperationException("Conta inativa. Não é possível realizar depósito.");

        conta.Saldo += valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Deposito,
            Valor = valor,
            Descricao = string.IsNullOrWhiteSpace(descricao) ? "Depósito em conta" : descricao,
            DataHora = DateTime.Now
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        return conta;
    }

    // 2. SAQUE
    public async Task<Conta> SacarAsync(int contaId, decimal valor, string? descricao = null)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == contaId);
        if (conta == null)
            throw new KeyNotFoundException("Conta não encontrada.");

        if (!conta.Ativa)
            throw new InvalidOperationException("Conta inativa. Não é possível realizar saque.");

        if (conta.Saldo < valor)
            throw new InvalidOperationException("Saldo insuficiente para realizar o saque.");

        conta.Saldo -= valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Tipo = TipoTransacao.Saque,
            Valor = valor,
            Descricao = string.IsNullOrWhiteSpace(descricao) ? "Saque em conta" : descricao,
            DataHora = DateTime.Now
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        return conta;
    }

    // 3. TRANSFERÊNCIA ENTRE CONTAS (ex.: Maria para João)
    public async Task TransferirAsync(int contaOrigemId, int contaDestinoId, decimal valor, string? descricao = null)
    {
        if (contaOrigemId == contaDestinoId)
            throw new ArgumentException("A conta de origem e a conta de destino devem ser diferentes.");

        if (valor <= 0)
            throw new ArgumentException("O valor da transferência deve ser maior que zero.");

        var origem = await _context.Contas.FirstOrDefaultAsync(c => c.Id == contaOrigemId);
        if (origem == null)
            throw new KeyNotFoundException("Conta de origem não encontrada.");

        var destino = await _context.Contas.FirstOrDefaultAsync(c => c.Id == contaDestinoId);
        if (destino == null)
            throw new KeyNotFoundException("Conta de destino não encontrada.");

        if (!origem.Ativa || !destino.Ativa)
            throw new InvalidOperationException("Uma ou ambas as contas estão inativas.");

        if (origem.Saldo < valor)
            throw new InvalidOperationException("Saldo insuficiente na conta de origem.");

        origem.Saldo -= valor;
        destino.Saldo += valor;

        var textoBase = string.IsNullOrWhiteSpace(descricao) ? "Transferência entre contas" : descricao;

        var transacaoOrigem = new Transacao
        {
            ContaId = origem.Id,
            Tipo = TipoTransacao.TransferenciaEnviada,
            Valor = valor,
            Descricao = $"{textoBase} (para conta {destino.Id})",
            DataHora = DateTime.Now
        };

        var transacaoDestino = new Transacao
        {
            ContaId = destino.Id,
            Tipo = TipoTransacao.TransferenciaRecebida,
            Valor = valor,
            Descricao = $"{textoBase} (da conta {origem.Id})",
            DataHora = DateTime.Now
        };

        _context.Transacoes.AddRange(transacaoOrigem, transacaoDestino);
        await _context.SaveChangesAsync();
    }

    // 4. EXTRATO COM FILTROS (data início, data fim e tipo)
    public async Task<List<Transacao>> ObterExtratoAsync(
        int contaId,
        DateTime? dataInicio = null,
        DateTime? dataFim = null,
        TipoTransacao? tipo = null)
    {
        var contaExiste = await _context.Contas.AnyAsync(c => c.Id == contaId);
        if (!contaExiste)
            throw new KeyNotFoundException("Conta não encontrada.");

        var query = _context.Transacoes.Where(t => t.ContaId == contaId);

        if (dataInicio.HasValue)
            query = query.Where(t => t.DataHora >= dataInicio.Value);

        if (dataFim.HasValue)
            query = query.Where(t => t.DataHora <= dataFim.Value);

        if (tipo.HasValue)
            query = query.Where(t => t.Tipo == tipo.Value);

        return await query
            .OrderByDescending(t => t.DataHora)
            .ToListAsync();
    }
}