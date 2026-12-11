using BancoAula.API.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.API.Services;

public class EmprestimoService
{
    private readonly BancoContext _context;

    public EmprestimoService(BancoContext context)
    {
        _context = context;
    }

    public async Task<object> SolicitarEmprestimoAsync(int contaId, decimal valor, int parcelas)
    {
        if (valor <= 0)
            throw new Exception("O valor do empréstimo deve ser maior que zero.");

        if (parcelas <= 0)
            throw new Exception("A quantidade de parcelas deve ser maior que zero.");

        var conta = await _context.Contas.FirstOrDefaultAsync(c => c.Id == contaId);
        if (conta == null)
            throw new Exception("Conta não encontrada.");

        if (!conta.Ativa)
            throw new Exception("Conta inativa.");

        conta.Saldo += valor;

        var valorParcela = Math.Round(valor / parcelas, 2);

        await _context.SaveChangesAsync();

        return new
        {
            mensagem = "Empréstimo aprovado e creditado na conta.",
            contaId = conta.Id,
            saldoAtual = conta.Saldo,
            valorEmprestimo = valor,
            quantidadeParcelas = parcelas,
            valorAproximadoParcela = valorParcela
        };
    }
}