# 💰 BancoChu API

Uma API bancária desenvolvida em **.NET 6**, com arquitetura em camadas, autenticação JWT, versionamento de API, validações com FluentValidation e persistência em **PostgreSQL**.  
O projeto foi construído com foco em **boas práticas**, **testabilidade**, **organização modular** e **observabilidade**.


------------------------------------------------------------
ARQUITETURA DA SOLUÇÃO
------------------------------------------------------------

BancoChuSolution/
├── src/
│ ├── BancoChu.Api # Camada de apresentação (Controllers, Program, Middlewares, Swagger)
│ │	└── Dockerfile # Build da aplicação .NET
│ ├── BancoChu.Application # Casos de uso e serviços de aplicação
│ ├── BancoChu.CrossCutting # Configurações compartilhadas (DI, autenticação, versionamento, validação)
│ ├── BancoChu.Domain # Entidades e enums de domínio puro (sem dependências)
│ └── BancoChu.Infrastructure # Acesso a dados, repositórios e contexto EF Core
│
├── tests/
│ └── BancoChu.Tests # Testes unitários e de integração (xUnit + FluentAssertions)
│
└── docker/
  └── docker-compose.yml # Infraestrutura: API + PostgreSQL


------------------------------------------------------------
TECNOLOGIAS E DEPENDÊNCIAS
------------------------------------------------------------

| Camada | Tecnologias |
|--------|--------------|
| **API** | ASP.NET Core 6, Swagger, JWT, API Versioning |
| **Application** | FluentValidation, DTOs, xUnit (testes) |
| **Domain** | Entidades ricas (`Account`, `Transaction`) e enums (`TransactionType`, `TransactionCategory`) |
| **Infrastructure** | Entity Framework Core + PostgreSQL, Repositórios, Migrations automáticas |
| **CrossCutting** | Injeção de dependências, logging, autenticação, versionamento e validação |
| **Containerização** | Docker, Docker Compose |


------------------------------------------------------------
PRÉ REQUISITOS
------------------------------------------------------------

- [.NET SDK 6.0+](https://dotnet.microsoft.com/download/dotnet/6.0)
- [Docker e Docker Compose](https://docs.docker.com/get-docker/)
- (Opcional) [Postman](https://www.postman.com/downloads/) para testar as rotas


------------------------------------------------------------
DOCUMENTAÇÃO
------------------------------------------------------------

Uma API bancária desenvolvida em .NET 6, com arquitetura modular, autenticação JWT,
versionamento de API, validações com FluentValidation e persistência em PostgreSQL.
Construída com foco em boas práticas, testabilidade e organização limpa.


------------------------------------------------------------
ARQUITETURA DA SOLUÇÃO
------------------------------------------------------------

BancoChu.Api -> Camada de apresentação (Controllers, Swagger)
BancoChu.Application -> Casos de uso e serviços
BancoChu.CrossCutting -> Injeção de dependências, autenticação, validação
BancoChu.Domain -> Entidades e enums de domínio puro
BancoChu.Infrastructure -> Acesso a dados e repositórios EF Core
BancoChu.Tests -> Testes unitários e de integração (xUnit)


------------------------------------------------------------
TECNOLOGIAS UTILIZADAS
------------------------------------------------------------

- ASP.NET Core 6, Swagger, JWT, API Versioning
- FluentValidation, xUnit, FluentAssertions
- PostgreSQL + EF Core + Migrations automáticas
- Docker e Docker Compose
- Clean Architecture


------------------------------------------------------------
EXECUÇÃO VIA DOCKER
------------------------------------------------------------

No diretório `BancoChuSolution/docker`:

	docker compose up -d --build

Isso iniciará:

	banco-chu-api → em http://localhost:5000
	banco-chu-db (PostgreSQL) → em localhost:5432

Verifique se os containers estão ativos:

	docker ps

Endpoints:

- API: http://localhost:5000
- DB: PostgreSQL localhost:5432


------------------------------------------------------------
DEPURAÇÃO LOCAL (SEM DOCKER)
------------------------------------------------------------

1. Criar banco BancoChuDb no PostgreSQL local

2. Configurar appsettings.json:
"DefaultConnection":
"Host=localhost;Port=5432;Database=BancoChuDb;Username=postgres;Password=postgres"

3. Rodar migrações:
dotnet ef database update

4. Executar aplicação:
dotnet run

5. Swagger: http://localhost:5000/swagger


------------------------------------------------------------
AUTENTICAÇÃO JWT
------------------------------------------------------------

POST /api/v1/auth/login

{
	"email": "admin@chu.com",
	"password": "123456"
}

Token válido por 1 hora.


------------------------------------------------------------
ENDPOINTS PRINCIPAIS
------------------------------------------------------------

/api/v1/accounts
- POST: criar conta
- GET: buscar por ID/documento
- PUT: atualizar conta
- DELETE: excluir
- /credit /debit: operações manuais

/api/v1/transfers
- POST: realizar transferência entre contas

/api/v1/statements
- GET: extrato com filtros


------------------------------------------------------------
TESTES AUTOMATIZADOS
------------------------------------------------------------

Executar:

	cd tests/BancoChu.Tests
	dotnet test


------------------------------------------------------------
DECISÕES DE DESIGN
------------------------------------------------------------

- Clean Architecture
- JWT + Roles básicas
- FluentValidation global
- API Versioning


------------------------------------------------------------
AUTORA
------------------------------------------------------------

Clarissa Abreu
Backend Developer (.NET / C#)