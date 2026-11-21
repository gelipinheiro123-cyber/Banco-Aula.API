public class Emprestimo
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public int prazo { get; set; }
    public decimal TaxaJuros { get; set; }
    public DateTime datasolicitacao { get; set; }
    public DateTime datavencimento { get; set; }
    public string Status { get; set; } = "pendente";
    
   public Cliente? Cliente { get; set; }
    public int ClienteId { get; set; }
}