using Banco_Aula.API.Models;

namespace BancoAula.API.DTOs;

public class ContaResponseDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int AgenciaId { get; set; }
    public string Numero { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public decimal Saldo { get; set; }
    public bool Ativa { get; set; }
}