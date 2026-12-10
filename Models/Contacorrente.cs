using Banco_Aula.API.Models;

public class ContaCorrente
{
    public int Id { get; set; }
    public string NumeroConta { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; } = true;

    public void Depositar(decimal valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
        }
    }

    public bool Sacar(decimal valor)
    {
        if (valor > 0 && valor <= Saldo)
        {
            Saldo -= valor;
            return true;
        }

        return false;
    }
}