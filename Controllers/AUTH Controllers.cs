using BancoAula.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Usuario))
        {
            return BadRequest("Informe o usuário para gerar o token.");
        }

        var token = _tokenService.GerarToken(request.Usuario);

        return Ok(new
        {
            token = token
        });
    }

    public class LoginRequest
    {
        public string Usuario { get; set; } = string.Empty;
    }
}