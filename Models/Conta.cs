public class Conta
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string Numero { get; set; } = "";
    public string Tipo { get; set; } = "corrente";
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; } = true;
    public Cliente? Cliente { get; set; }
    public int AgenciaId { get; set; }
    public Agencia? Agencia { get; set; }
}