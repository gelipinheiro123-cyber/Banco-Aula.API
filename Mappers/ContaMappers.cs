using Banco_Aula.API.Models;

namespace BancoAula.API.Mappers;

public static class ContaMapper
{
    public static object ParaResposta(Conta conta)
    {
        return new
        {
            conta.Id,
            conta.ClienteId,
            conta.AgenciaId,
            conta.Numero,
            conta.Tipo,
            conta.Saldo,
            conta.Ativa
        };
    }
}
