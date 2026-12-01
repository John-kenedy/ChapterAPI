# Chapter API - Gerenciamento de Livros 

## Sobre o projeto

API REST para gerenciamento de livros, desenvolvida como projeto acadêmico do curso Bolsa Futuro Digital.

## Tecnologias

- C# e ASP.NET Core (.NET 10)
- Entity Framework Core
- SQL Server
- JWT para autenticação
- Swagger / OpenAPI

## Funcionalidades

- Cadastrar livros
- Listar livros
- Consultar livros por ID
- Atualizar livros
- Excluir livros com autenticação JWT
- Realizar login e gerar token JWT

## Endpoints

| Método | Rota | Função |
|---|---|---|
| POST | /api/auth/login | Autenticação |
| GET | /api/livros | Listar livros |
| GET | /api/livros/{id} | Consultar livro |
| POST | /api/livros | Cadastrar livro |
| PUT | /api/livros/{id} | Atualizar livro |
| DELETE | /api/livros/{id} | Excluir livro (JWT) |

## Execução

Requisitos: .NET 10 SDK e SQL Server.

Configure o banco ChapterDB, a conexão DefaultConnection e uma chave JWT por meio do .NET User Secrets.

Execute:

    dotnet restore
    dotnet run --urls http://localhost:5000

Documentação Swagger:

http://localhost:5000/swagger

## Segurança

A API utiliza autenticação JWT e verificação de senhas por hash. A exclusão de livros exige autenticação.

## Projeto acadêmico

Desenvolvido para demonstrar conhecimentos em APIs REST, CRUD, banco de dados relacional, autenticação e documentação.
