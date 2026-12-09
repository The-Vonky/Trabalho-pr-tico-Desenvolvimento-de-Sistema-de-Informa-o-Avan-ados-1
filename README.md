# Gestão de Obrigações Fiscais

Sistema Web e API REST desenvolvidos em C# e .NET 8 para o gerenciamento de empresas e suas obrigações fiscais em um escritório contábil.

O projeto tem como objetivo aplicar conceitos de desenvolvimento Web, arquitetura em camadas, persistência de dados, regras de negócio e integração por meio de uma API REST.

## 1. Identificação acadêmica

| Item | Descrição |
|---|---|
| Instituição | UNIPAM |
| Curso | Sistemas de Informação |
| Disciplina | Desenvolvimento em C# e .NET Core |
| Turma | 6º Período A |
| Integrantes | Deywid Braga Rosa e Luis Paulo Magalhães |
| Domínio | Escritório Contábil |

## 2. Funcionalidades

- Cadastro, consulta, edição e exclusão de empresas.
- Cadastro, consulta, edição e exclusão de obrigações fiscais.
- Controle de valores e datas de vencimento.
- Controle da situação de pagamento das obrigações.
- Validação e verificação de duplicidade de CNPJ.
- Relacionamento entre empresas e obrigações fiscais.
- Disponibilização de API REST com documentação Swagger.
- Persistência de dados em PostgreSQL.

## 3. Tecnologias utilizadas

- C#;
- .NET 8;
- ASP.NET Core MVC;
- ASP.NET Core Web API;
- Razor e Tag Helpers;
- Entity Framework Core 8;
- PostgreSQL;
- Npgsql;
- Swagger (Swashbuckle);
- Bootstrap 5.

## 4. Arquitetura do projeto

O sistema utiliza arquitetura em camadas, separando as responsabilidades de domínio, persistência, regras de negócio e apresentação.

```
GestaoObrigacoes.sln
└── src/
    ├── GestaoObrigacoes.Domain
    │   ├── Entities/
    │   ├── Enums/
    │   ├── Exceptions/
    │   └── Interfaces/
    │
    ├── GestaoObrigacoes.Infrastructure
    │   ├── Data/
    │   ├── Configurations/
    │   ├── Repositories/
    │   └── Migrations/
    │
    ├── GestaoObrigacoes.Application
    │   ├── Interfaces/
    │   └── Services/
    │
    └── GestaoObrigacoes.Web
        ├── Controllers/
        ├── Controllers/Api/
        ├── Models/
        └── Views/
```

### Responsabilidades das camadas

| Camada | Responsabilidade |
|---|---|
| Domain | Entidades, interfaces, enums e exceções de domínio. |
| Infrastructure | Banco de dados, repositórios, mapeamentos e migrations. |
| Application | Serviços, validações e regras de negócio. |
| Web | Controllers MVC, API REST, ViewModels, DTOs e interface gráfica. |

A separação das responsabilidades facilita a manutenção, a organização e a evolução do sistema.

## 5. Modelagem de dados

### Entidade Empresa

| Atributo | Descrição |
|---|---|
| Id | Identificador da empresa |
| RazaoSocial | Razão social |
| Cnpj | Cadastro Nacional da Pessoa Jurídica |
| RegimeTributario | Regime tributário da empresa |
| DataCadastro | Data de cadastramento |

### Entidade Obrigacao

| Atributo | Descrição |
|---|---|
| Id | Identificador da obrigação |
| Descricao | Descrição da obrigação fiscal |
| Valor | Valor da obrigação |
| DataVencimento | Data de vencimento |
| Paga | Situação de pagamento |
| EmpresaId | Chave estrangeira da empresa |

### Relacionamento

```
Empresa (1) ────────── (N) Obrigacao
```

Uma empresa pode possuir várias obrigações fiscais, enquanto cada obrigação pertence a uma única empresa.

## 6. Regras de negócio

As regras de negócio são centralizadas na camada Application, evitando a duplicação de validações nos Controllers.

| Código | Regra de negócio |
|---|---|
| RN01 | Não permitir a exclusão de empresas que possuam obrigações vinculadas. |
| RN02 | O CNPJ deve ser válido e único. |
| RN03 | O valor da obrigação deve ser maior que zero. |
| RN04 | Não permitir vencimentos retroativos no cadastro. Na edição, uma data antiga pode ser mantida, mas não pode ser alterada para outra data retroativa. |
| RN05 | A empresa vinculada à obrigação deve existir. |

O banco de dados também possui restrição de exclusão na chave estrangeira (ON DELETE RESTRICT) e índice único para o CNPJ.

Violações das regras de negócio são tratadas por meio de RegraNegocioException, retornando HTTP 400 na API ou mensagens de validação na interface Web.

## 7. Instalação e execução

### Pré-requisitos

- .NET SDK 8;
- PostgreSQL;
- Terminal ou ambiente de desenvolvimento compatível.

### Configuração do banco de dados

A string de conexão está localizada em:

```
src/GestaoObrigacoes.Web/appsettings.json
```

Configuração para desenvolvimento local:

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

Caso o PostgreSQL utilize outras credenciais, altere a configuração de conexão.

As credenciais apresentadas são destinadas exclusivamente ao ambiente de desenvolvimento local. Em produção, devem ser utilizadas variáveis de ambiente ou mecanismos seguros de armazenamento de segredos.

### Executando o projeto

Na raiz do repositório, execute:

**1. Restaurar as dependências:**

```bash
dotnet restore
dotnet tool restore
```

**2. Aplicar as migrations:**

```bash
dotnet ef database update --project src/GestaoObrigacoes.Infrastructure --startup-project src/GestaoObrigacoes.Web
```

O banco de dados e suas tabelas serão criados caso ainda não existam e o usuário possua as permissões necessárias.

**3. Iniciar a aplicação:**

```bash
dotnet run --project src/GestaoObrigacoes.Web
```

### Endereços de acesso

| Recurso | Endereço |
|---|---|
| Página inicial | http://localhost:5080 |
| Empresas | http://localhost:5080/Empresas |
| Obrigações | http://localhost:5080/Obrigacoes |
| Swagger | http://localhost:5080/swagger |

Caso a aplicação utilize outra porta, consulte o endereço apresentado no terminal.

### Criando uma nova migration

```bash
dotnet ef migrations add NomeDaMigration --project src/GestaoObrigacoes.Infrastructure --startup-project src/GestaoObrigacoes.Web
```

## 8. API REST

A API permite realizar operações de cadastro, consulta, atualização e exclusão utilizando requisições HTTP e dados no formato JSON.

### Endpoints de empresas

| Método | Endpoint | Operação |
|---|---|---|
| GET | /api/empresas | Listar empresas |
| GET | /api/empresas/{id} | Consultar empresa |
| POST | /api/empresas | Cadastrar empresa |
| PUT | /api/empresas/{id} | Atualizar empresa |
| DELETE | /api/empresas/{id} | Excluir empresa |

### Endpoints de obrigações

| Método | Endpoint | Operação |
|---|---|---|
| GET | /api/obrigacoes | Listar obrigações |
| GET | /api/obrigacoes/{id} | Consultar obrigação |
| POST | /api/obrigacoes | Cadastrar obrigação |
| PUT | /api/obrigacoes/{id} | Atualizar obrigação |
| DELETE | /api/obrigacoes/{id} | Excluir obrigação |

### Códigos HTTP

| Código | Descrição |
|---|---|
| 200 OK | Consulta ou atualização realizada com sucesso |
| 201 Created | Registro criado com sucesso |
| 204 No Content | Registro excluído com sucesso |
| 400 Bad Request | Dados inválidos ou violação de regra de negócio |
| 404 Not Found | Registro não encontrado |

## 9. Exemplos de requisições

### Cadastrar empresa

POST /api/empresas

```json
{
  "razaoSocial": "Padaria Pão Dourado Ltda",
  "cnpj": "11.222.333/0001-81",
  "regimeTributario": "SimplesNacional"
}
```

Regimes tributários disponíveis:

- SimplesNacional
- LucroPresumido
- LucroReal

### Cadastrar obrigação

POST /api/obrigacoes

```json
{
  "descricao": "DAS - Simples Nacional 12/2026",
  "valor": 1850.75,
  "dataVencimento": "2027-01-20",
  "paga": false,
  "empresaId": 1
}
```

A empresa deve ser cadastrada previamente. Utilize um ID existente e uma data de vencimento igual ou posterior à data atual.

### Atualizar obrigação

PUT /api/obrigacoes/1

```json
{
  "descricao": "DAS - Simples Nacional 12/2026",
  "valor": 1920.40,
  "dataVencimento": "2027-01-20",
  "paga": true,
  "empresaId": 1
}
```

### Exemplo de retorno

GET /api/obrigacoes/1

```json
{
  "id": 1,
  "descricao": "DAS - Simples Nacional 12/2026",
  "valor": 1920.40,
  "dataVencimento": "2027-01-20",
  "paga": true,
  "empresaId": 1,
  "empresaRazaoSocial": "Padaria Pão Dourado Ltda"
}
```

### Exemplo de erro de validação

Ao tentar cadastrar uma obrigação com valor negativo, a API deverá retornar HTTP 400.

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Regra de negócio violada",
  "status": 400,
  "detail": "O valor da obrigação deve ser maior que zero."
}
```

Os exemplos de requisições também estão disponíveis no arquivo:

```
src/GestaoObrigacoes.Web/GestaoObrigacoes.Web.http
```

## 10. Interface Web

A interface foi desenvolvida utilizando ASP.NET Core MVC, Razor e Bootstrap 5.

### Empresas

- Listagem de empresas cadastradas.
- Cadastro e edição de informações.
- Exclusão de empresas sem obrigações vinculadas.
- Exibição de mensagens de validação.

### Obrigações fiscais

- Listagem das obrigações cadastradas.
- Cadastro e edição de obrigações.
- Vinculação com uma empresa.
- Controle da situação de pagamento.
- Exclusão de obrigações.
- Exibição de mensagens de validação.

## 11. Cenários de teste

Os seguintes cenários podem ser utilizados para validar o funcionamento do sistema por meio da interface Web ou do Swagger.

| Teste | Resultado esperado |
|---|---|
| Cadastrar empresa com CNPJ válido | Cadastro realizado |
| Cadastrar CNPJ duplicado | Operação bloqueada |
| Cadastrar CNPJ inválido | Operação bloqueada |
| Cadastrar obrigação com valor positivo | Cadastro realizado |
| Cadastrar obrigação com valor negativo ou zero | Operação bloqueada |
| Cadastrar obrigação com vencimento retroativo | Operação bloqueada |
| Vincular obrigação a uma empresa inexistente | Operação bloqueada |
| Excluir empresa com obrigações vinculadas | Operação bloqueada |
| Excluir empresa sem obrigações vinculadas | Exclusão realizada |
| Atualizar situação de pagamento | Registro atualizado |

## 12. Conclusão

O projeto Gestão de Obrigações Fiscais demonstra a aplicação prática dos conceitos de desenvolvimento Web com C# e .NET, arquitetura em camadas, API REST, operações CRUD, relacionamento entre entidades e persistência de dados.

A organização do sistema permite maior facilidade de manutenção, reutilização de código e evolução de funcionalidades.

---

Desenvolvido por Deywid Braga Rosa e Luis Paulo Magalhães.

Sistemas de Informação — 6º Período A — UNIPAM.
