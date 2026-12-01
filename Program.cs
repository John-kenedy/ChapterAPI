using Chapter.API.Swagger;
using Chapter.API.Data;
using Chapter.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

// Controladores e serviços
builder.Services.AddControllers();
builder.Services.AddScoped<SenhaService>();

// Banco de dados SQL Server
builder.Services.AddDbContext<ChapterDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Documentação Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Chapter API — Gerenciamento de Livros",
        Version = "v1",
        Description =
            "API REST desenvolvida em ASP.NET Core para gerenciamento " +
            "de livros, com operações CRUD, integração com SQL Server " +
            "e autenticação JWT."
    });

    // Autenticação JWT na interface Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description =
            "Informe o token JWT obtido no endpoint /api/auth/login."
    });

    options.OperationFilter<JwtSecurityOperationFilter>();
});

// Autenticação JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException(
        "Chave JWT não configurada.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Swagger disponível em desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Chapter API v1");

        options.DocumentTitle =
            "Chapter API | Documentação";

        options.DefaultModelsExpandDepth(-1);
    });
}

// Pipeline HTTP
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
