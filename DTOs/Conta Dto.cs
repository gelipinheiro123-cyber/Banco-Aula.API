public record ContaDto
{
    public ContaDto Tipo{ get; set; } 
    public int Id { get; set; }
    public int Numero { get; set; }
    public decimal Saldo { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }
    public bool Ativa { get; set; }
}                                       