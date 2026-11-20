public class emprestimo
{
    public int Id { get; set; }
    public decimal Valor { get; set; }
    public int Parcelas { get; set; }
    public DateTime Data { get; set; }
    public cliente? Cliente { get; set; }
    public int ClienteId { get; set; }
}