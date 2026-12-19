using System.ComponentModel.DataAnnotations.Schema;

namespace Banco_Aula.API.Models;

public enum TipoConta
{
    Corrente,
    Poupanca,
    Salario
}
[Table("Conta")]
public class Conta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }
    public int Numero { get; set; } 
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; } = true;

    public Cliente? Cliente { get; set; }
    public Agencia? Agencia { get; set; }
    public List<Transacao> Transacoes { get; set; } = new();
}