using Banco_Aula.API.Models;
using BancoAula.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimentacaoController : ControllerBase
{
    private readonly MovimentacaoService _service;

    public MovimentacaoController(MovimentacaoService service)
    {
        _service = service;
    }

    public record OperacaoContaRequest(int ContaId, decimal Valor, string? Descricao = null);
    public record TransferenciaRequest(int ContaOrigemId, int ContaDestinoId, decimal Valor, string? Descricao = null);

    [HttpPost("deposito")]
    public async Task<IActionResult> Depositar([FromBody] OperacaoContaRequest request)
    {
        try
        {
            var conta = await _service.DepositarAsync(request.ContaId, request.Valor, request.Descricao);
            return Ok(new { mensagem = "Depósito realizado com sucesso.", saldoAtual = conta.Saldo });
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPost("saque")]
    public async Task<IActionResult> Sacar([FromBody] OperacaoContaRequest request)
    {
        try
        {
            var conta = await _service.SacarAsync(request.ContaId, request.Valor, request.Descricao);
            return Ok(new { mensagem = "Saque realizado com sucesso.", saldoAtual = conta.Saldo });
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpPost("transferencia")]
    public async Task<IActionResult> Transferir([FromBody] TransferenciaRequest request)
    {
        try
        {
            await _service.TransferirAsync(
                request.ContaOrigemId,
                request.ContaDestinoId,
                request.Valor,
                request.Descricao);

            return Ok(new { mensagem = "Transferência realizada com sucesso." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    [HttpGet("extrato/{contaId}")]
    public async Task<IActionResult> ObterExtrato(
        int contaId,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] TipoTransacao? tipo)
    {
        try
        {
            var extrato = await _service.ObterExtratoAsync(contaId, dataInicio, dataFim, tipo);
            return Ok(extrato);
        }
        catch (Exception ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }
}