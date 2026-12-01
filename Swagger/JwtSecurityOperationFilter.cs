
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Chapter.API.Swagger;

public class JwtSecurityOperationFilter : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var exigeAutenticacao =
            context.MethodInfo.IsDefined(
                typeof(AuthorizeAttribute), true)
            || (context.MethodInfo.DeclaringType?.IsDefined(
                typeof(AuthorizeAttribute), true) ?? false);

        if (!exigeAutenticacao)
            return;

        operation.Security ??= new List<OpenApiSecurityRequirement>();

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer")] = new List<string>()
        });

        operation.Responses?.TryAdd(
            "401",
            new OpenApiResponse
            {
                Description = "Não autenticado: token ausente ou inválido."
            });

        operation.Responses?.TryAdd(
            "403",
            new OpenApiResponse
            {
                Description = "Acesso proibido."
            });
    }
}
