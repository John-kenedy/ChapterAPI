
using Chapter.API.Models;
using Microsoft.AspNetCore.Identity;

namespace Chapter.API.Ferramentas;

public static class GeradorSenha
{
    public static string Gerar(string senha)
    {
        var usuario = new Usuario();
        var hasher = new PasswordHasher<Usuario>();

        return hasher.HashPassword(usuario, senha);
    }
}