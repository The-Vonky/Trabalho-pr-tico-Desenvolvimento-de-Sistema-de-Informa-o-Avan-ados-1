# Gestão de Obrigações — Trabalho Prático C# / .NET Core

Trabalho Prático — **Desenvolvimento Web e API REST em C# / .NET Core**
Disciplina: Desenvolvimento em C# e .NET Core — Sistemas de Informação (UNIPAM)

## 1. Identificação

| Item | Descrição |
|---|---|
| **Integrantes** | Deywid Braga Rosa e Luis Paulo Magalhães |
| **Turma** | 6°p A |
| **Domínio escolhido** | Escritório Contábil — controle das obrigações fiscais das empresas clientes |
| **Entidade pai (1)** | `Empresa` — Id, RazaoSocial, Cnpj, RegimeTributario, DataCadastro |
| **Entidade filha (N)** | `Obrigacao` — Id, Descricao, Valor, DataVencimento, Paga, EmpresaId (FK) |
| **Relacionamento** | Empresa (1) → Obrigação (N) |

## 2. Tecnologias

- .NET 8 (ASP.NET Core MVC + Razor + Web API)
- Entity Framework Core 8 (Code-First + Migrations)
- PostgreSQL (provider `Npgsql.EntityFrameworkCore.PostgreSQL`)
- Swagger (Swashbuckle) para testar a API
- Bootstrap 5 (via CDN) nas Views

## 3. Arquitetura em camadas

```
GestaoObrigacoes.sln
└── src/
    ├── GestaoObrigacoes.Domain          (Class Library — não depende de nenhum projeto)
    │   ├── Entities/        Empresa, Obrigacao
    │   ├── Enums/           RegimeTributario
    │   ├── Exceptions/      RegraNegocioException, EntidadeNaoEncontradaException
    │   └── Interfaces/      IRepository<T>, IEmpresaRepository, IObrigacaoRepository
    │
    ├── GestaoObrigacoes.Infrastructure  (Class Library → Domain)
    │   ├── Data/            AppDbContext
    │   ├── Configurations/  Mapeamentos Fluent API (EF Core)
    │   ├── Repositories/    Repository<T>, EmpresaRepository, ObrigacaoRepository
    │   └── Migrations/      Histórico de migrations (PostgreSQL)
    │
    ├── GestaoObrigacoes.Application     (Class Library → Domain)
    │   ├── Interfaces/      IEmpresaService, IObrigacaoService
    │   └── Services/        EmpresaService, ObrigacaoService (regras de negócio)
    │
    └── GestaoObrigacoes.Web             (ASP.NET Core MVC → Application + Infrastructure)
        ├── Controllers/     EmpresasController, ObrigacoesController (MVC/Razor)
        ├── Controllers/Api/ EmpresasController, ObrigacoesController ([ApiController])
        ├── Models/          ViewModels (formulários) e DTOs (API)
        └── Views/           .cshtml com Tag Helpers (asp-for, asp-action, asp-controller)
```

## 4. Regras de negócio (camada Application/Service)

Todas ficam nos *Services*, fora dos Controllers, e lançam `RegraNegocioException`
(convertida em **400 Bad Request** na API e em mensagem de validação nas telas).

| Código | Regra | Onde |
|---|---|---|
| RN01 | **Não permite excluir uma Empresa que possua Obrigações vinculadas** | `EmpresaService.ExcluirAsync` |
| RN02 | CNPJ deve ser válido (dígitos verificadores) e único | `EmpresaService` |
| RN03 | **Valor da obrigação deve ser maior que zero** | `ObrigacaoService` |
| RN04 | **Não permite data de vencimento retroativa** (anterior a hoje) no cadastro; na edição, só bloqueia se a data for alterada para o passado | `ObrigacaoService` |
| RN05 | A empresa informada na obrigação deve existir | `ObrigacaoService` |

Além disso, o banco tem `ON DELETE RESTRICT` na chave estrangeira e índice único no CNPJ.

## 5. Comandos de execução

### Pré-requisitos

- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL rodando em `localhost:5432` com usuário `postgres` / senha `postgres`

A string de conexão está em `src/GestaoObrigacoes.Web/appsettings.json`:

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

> Se o seu PostgreSQL usar outra senha, altere apenas esse arquivo.
> O banco `trabalho_dotnet` é criado automaticamente pela migration.

### Passo a passo (na raiz do repositório)

```bash
# 1) Restaurar pacotes e a ferramenta dotnet-ef (manifesto em .config/dotnet-tools.json)
dotnet restore
dotnet tool restore

# 2) Aplicar as migrations no PostgreSQL (cria o banco e as tabelas)
dotnet ef database update --project src/GestaoObrigacoes.Infrastructure --startup-project src/GestaoObrigacoes.Web

# 3) Iniciar a aplicação
dotnet run --project src/GestaoObrigacoes.Web
```

> Alternativa: com o `dotnet-ef` instalado globalmente (`dotnet tool install --global dotnet-ef --version 8.0.11`),
> o comando do passo 2 é o mesmo.

### Endereços

| O quê | URL |
|---|---|
| Aplicação MVC | http://localhost:5080 |
| Empresas (CRUD) | http://localhost:5080/Empresas |
| Obrigações (CRUD) | http://localhost:5080/Obrigacoes |
| Swagger (API) | http://localhost:5080/swagger |

### Criar uma nova migration (se alterar o modelo)

```bash
dotnet ef migrations add NomeDaMigration --project src/GestaoObrigacoes.Infrastructure --startup-project src/GestaoObrigacoes.Web
```

## 6. API REST

Rota base `api/[controller]`, respostas em JSON e códigos HTTP semânticos.

### Obrigações (entidade filha) — `api/obrigacoes`

| Método | Rota | Descrição | Retornos |
|---|---|---|---|
| GET | `/api/obrigacoes` | Lista todas | 200 |
| GET | `/api/obrigacoes/{id}` | Busca por Id | 200, 404 |
| POST | `/api/obrigacoes` | Cria | 201 (+ header `Location`), 400 |
| PUT | `/api/obrigacoes/{id}` | Atualiza | 200, 400, 404 |
| DELETE | `/api/obrigacoes/{id}` | Remove | 204, 404 |

### Empresas — `api/empresas`

Mesmos 5 endpoints. `DELETE` retorna **400** se a empresa tiver obrigações (RN01).

### Exemplos de requisição JSON

> **Ordem sugerida:** cadastre primeiro uma empresa (o `empresaId` da obrigação precisa existir).
> Os mesmos exemplos estão prontos no arquivo `src/GestaoObrigacoes.Web/GestaoObrigacoes.Web.http`
> (pode ser executado no Visual Studio, Rider ou VS Code com a extensão REST Client).

**POST** `/api/empresas`

```json
{
  "razaoSocial": "Padaria Pão Dourado Ltda",
  "cnpj": "11.222.333/0001-81",
  "regimeTributario": "SimplesNacional"
}
```

> `regimeTributario`: `SimplesNacional`, `LucroPresumido` ou `LucroReal`.
> O CNPJ aceita com ou sem máscara; outro CNPJ válido para teste: `11.444.777/0001-61`.

**POST** `/api/obrigacoes` → `201 Created`

```json
{
  "descricao": "DAS - Simples Nacional 12/2026",
  "valor": 1850.75,
  "dataVencimento": "2027-01-20",
  "paga": false,
  "empresaId": 1
}
```

**PUT** `/api/obrigacoes/1` → `200 OK`

```json
{
  "descricao": "DAS - Simples Nacional 12/2026 (retificado)",
  "valor": 1920.40,
  "dataVencimento": "2027-01-20",
  "paga": true,
  "empresaId": 1
}
```

> `dataVencimento` no formato `yyyy-MM-dd` e **igual ou posterior à data de hoje** (RN04).

**Resposta de exemplo (GET `/api/obrigacoes/1`)**

```json
{
  "id": 1,
  "descricao": "DAS - Simples Nacional 12/2026 (retificado)",
  "valor": 1920.40,
  "dataVencimento": "2027-01-20",
  "paga": true,
  "empresaId": 1,
  "empresaRazaoSocial": "Padaria Pão Dourado Ltda"
}
```

**Exemplo de violação de regra (POST com `"valor": -10`) → `400 Bad Request`**

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Regra de negócio violada",
  "status": 400,
  "detail": "O valor da obrigação deve ser maior que zero."
}
```

## 7. Interface Web (MVC/Razor)

- **Empresas:** listar, cadastrar, editar e excluir (com bloqueio da RN01 exibido em alerta).
- **Obrigações:** listar exibindo o nome da Empresa (via `.Include()`), cadastrar e editar com
  `<select>` de empresas (`SelectList`), excluir; situação calculada (Paga / A vencer / Vencida).
- Formulários com Tag Helpers (`asp-for`, `asp-action`, `asp-controller`, `asp-items`,
  `asp-validation-for`) e validação no cliente e no servidor.
