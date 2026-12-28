# Cadência

Projetos e tarefas recorrentes em Blazor — concluir uma ocorrência gera a
próxima na data certa, com histórico preservado e conta própria isolada por
usuário.

> **Estado atual: Etapa 1 (fundação e segurança).** O projeto está sendo
> construído em etapas. Hoje existem a solução .NET 10 em projetos separados,
> cadastro/login/logout com ASP.NET Core Identity, PostgreSQL via EF Core e
> a página inicial. Projetos, Kanban, motor de recorrência, visão Hoje e
> dashboard entram nas próximas etapas — nada aqui finge estar pronto.

## Stack

- Blazor Web App (.NET 10), renderização interativa no servidor
- ASP.NET Core Identity com cookie (bloqueio após tentativas, mensagens
  genéricas de erro)
- PostgreSQL via EF Core (Npgsql)
- Projetos separados: `Domain`, `Application`, `Infrastructure`, `Web` e
  testes; dependências apontam para dentro
- Sem API pública: o Blazor acessa a camada Application diretamente

## Como rodar (desenvolvimento)

Pré-requisitos: .NET 10 SDK e PostgreSQL acessível.

1. Copie `.env.example` para `.env` e troque a senha. A connection string é
   lida só do ambiente (`ConnectionStrings__DefaultConnection`) — nenhum
   segredo é versionado.
2. Exporte a variável e aplique as migrations:

   ```bash
   export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=cadencia;Username=cadencia;Password=SUA_SENHA"
   dotnet tool restore
   dotnet ef database update --project src/Cadencia.Infrastructure
   ```

3. Rode a aplicação:

   ```bash
   dotnet run --project src/Cadencia.Web
   ```

   Acesse `http://localhost:5187`. O endpoint `/health` responde o estado
   da aplicação.

Docker Compose de fábrica, prints e README completo de vitrine entram na
etapa final.

## Testes

```bash
dotnet test Cadencia.slnx
```

Os testes atuais cobrem o relógio do usuário (data no fuso, fronteira
UTC × São Paulo), a política de conta (senha, bloqueio, mensagens que não
revelam se o e-mail existe) e a exigência de connection string por ambiente.
O CI roda build sem warnings, testes e aplica as migrations num PostgreSQL
real.
