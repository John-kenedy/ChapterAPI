
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Chapter.API.Data;
using Chapter.API.DTOs;
using Chapter.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Chapter.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly ChapterDbContext _context;
    private readonly SenhaService _senhaService;
    private readonly IConfiguration _configuration;

    public AuthController(
        ChapterDbContext context,
        SenhaService senhaService,
        IConfiguration configuration)
    {
        _context = context;
        _senhaService = senhaService;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dados)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == dados.Email);

        if (usuario == null ||
            !_senhaService.VerificarSenha(usuario, dados.Senha))
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        var chave = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Chave JWT não configurada.");

        var chaveBytes = Convert.FromBase64String(chave);

        var credenciais = new SigningCredentials(
            new SymmetricSecurityKey(chaveBytes),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,
                usuario.Email)
        };

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credenciais);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler()
                .WriteToken(token),
            tipo = "Bearer",
            expiraEmMinutos = 60
        });
    }
}
