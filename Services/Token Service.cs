using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace BancoAula.API.Services;

public class TokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GerarToken(string identificadorUsuario, string papel = "User")
    {
        var chaveSecreta = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Chave JWT (Jwt:Key) não configurada no appsettings.json.");

        var issuer = _configuration["Jwt:Issuer"] ?? "BancoAula.API";
        var audience = _configuration["Jwt:Audience"] ?? "BancoAula.API";

        var chaveBytes = Encoding.UTF8.GetBytes(chaveSecreta);
        var credenciais = new SigningCredentials(
            new SymmetricSecurityKey(chaveBytes),
            SecurityAlgorithms.HmacSha256
        );

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, identificadorUsuario),
            new Claim(ClaimTypes.Name, identificadorUsuario),
            new Claim(ClaimTypes.Role, papel)
        };

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: credenciais
        );

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}
