# FinanceAPI

API REST de finanças pessoais em C# e ASP.NET Core 8. Permite cadastrar usuários, autenticar com JWT e gerenciar contas e transações em PostgreSQL. Cada usuário acessa apenas suas próprias contas.

## O que o projeto demonstra

- Separação entre API, casos de uso, domínio e infraestrutura.
- Persistência e migrações com Entity Framework Core e Npgsql.
- Limites de requisições em cadastro e login.
- Atualização de saldo e registro de transação na mesma operação, com controle de concorrência.

## Como executar localmente

Pré-requisitos: SDK .NET 8, PostgreSQL com um banco novo para testes e a ferramenta `dotnet-ef` 8.x.

1. Configure `ConnectionStrings:DefaultConnection` e `Jwt:Key` com `dotnet user-secrets` no projeto `FinanceAPI/FinanceAPI.csproj`. Use uma chave aleatória de pelo menos 32 bytes, exclusiva do ambiente local. Não use credenciais de produção.
2. Na raiz da solução, execute:

```bash
dotnet restore FinanceAPI.sln
dotnet ef database update --project FinanceAPI.Infrastructure --startup-project FinanceAPI
dotnet run --project FinanceAPI
```

Execute a aplicação em `Development`. Abra `/swagger` no endereço local exibido no terminal.

## Fluxo para testar

| Método | Rota | Finalidade |
| --- | --- | --- |
| POST | `/api/users` | Cadastrar um usuário de teste |
| POST | `/api/auth/login` | Obter o token JWT |
| GET | `/api/accounts/me` | Listar suas contas |
| POST | `/api/accounts` | Criar uma conta |
| POST | `/api/transactions` | Registrar uma transação |
| GET | `/api/transactions/account/{accountId}` | Consultar as transações de uma conta |

Nas rotas de contas e transações, envie o JWT no cabeçalho `Authorization: Bearer <token>`.

Esta é a cópia pública do projeto para portfólio. Ela não contém credenciais de produção, não publica o serviço e é atualizada separadamente.
