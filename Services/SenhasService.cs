
using Chapter.API.Models;
using Microsoft.AspNetCore.Identity;

namespace Chapter.API.Services;

public class SenhaService
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    public string GerarHash(Usuario usuario, string senha)
    {
        return _hasher.HashPassword(usuario, senha);
    }

    public bool VerificarSenha(Usuario usuario, string senha)
    {
        var resultado = _hasher.VerifyHashedPassword(
            usuario,
            usuario.Senha,
            senha
        );

        return resultado != PasswordVerificationResult.Failed;
    }
}
