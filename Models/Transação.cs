namespace Banco_Aula.API.Models;

public enum TipoTransacao
{
    Deposito,
    Saque,
    TransferenciaEnviada,
    TransferenciaRecebida,
    Tarifa,
    Emprestimo,
    PagamentoParcela,
    PagamentoFatura
}

public class Transacao
{
    public int Id { get; set; }
    public int ContaId { get; set; }
    public string Descricao { get; set; } = "";
    public TipoTransacao Tipo { get; set; }
    public decimal Valor { get; set; }
    public DateTime DataHora { get; set; } = DateTime.Now;

    public Conta? Conta { get; set; }
}