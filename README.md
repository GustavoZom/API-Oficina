# Oficina Mecânica — Trabalho Prático (.NET 8 / ASP.NET Core MVC / API REST)

## 1. Identificação

- **Aluno(s):** _[PREENCHER: nome completo do(s) integrante(s)]_
- **Disciplina:** Desenvolvimento em C# e .NET Core — Sistemas de Informação, UNIPAM
- **Domínio escolhido:** Oficina Mecânica (cadastro de veículos e ordens de serviço)

### Entidades (relacionamento 1:N)

| Veiculo (1) | OrdemServico (N) |
|---|---|
| `Id` | `Id` |
| `Placa` | `Descricao` |
| `Modelo` | `DataEntrada` (data) |
| `Ano` | `Valor` (numérico) |
| `Proprietario` | `Status` (enum) |
| | `VeiculoId` (FK) |

## 2. Arquitetura (solução `OficinaMecanica.sln`)

```
src/
 ├── Oficina.Domain          -> Entidades, enums, exceções de negócio, IRepository (sem dependências)
 ├── Oficina.Infrastructure  -> DbContext, mapeamentos EF Core, Migrations (PostgreSQL), Repositories
 ├── Oficina.Application     -> Services com regras de negócio e validações
 └── Oficina.Web             -> MVC (Controllers, ViewModels, Views Razor) + API REST + Swagger
```

Dependências: `Web → Application, Infrastructure` · `Application → Domain` · `Infrastructure → Domain`.

### Regras de negócio (camada Service)

| Regra | Onde | Violação |
|---|---|---|
| Não excluir **Veículo** que possua ordens de serviço | `VeiculoService.ExcluirAsync` | `RegraNegocioException` |
| **Valor** da ordem de serviço deve ser maior que zero | `OrdemServicoService` | `RegraNegocioException` |
| **Data de entrada** não pode ser retroativa | `OrdemServicoService` | `RegraNegocioException` |
| Placa única e ano entre 1900 e ano atual + 1 | `VeiculoService` | `RegraNegocioException` |

No MVC as exceções viram mensagens na tela; na API viram `400 Bad Request` (ou `404 Not Found`).

## 3. Pré-requisitos

- .NET SDK 8.0
- PostgreSQL rodando em `localhost:5432` (usuário `postgres`, senha `postgres`)
- Ferramenta do EF Core: `dotnet tool install --global dotnet-ef`

Opcional — subir o PostgreSQL com Docker:

```bash
docker run --name pg-oficina -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16
```

A string de conexão está em `src/Oficina.Web/appsettings.json`:

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

## 4. Comandos de execução

Na **raiz** do repositório:

```bash
# 1. Restaurar pacotes
dotnet restore

#2. Instalar 
dotnet tool install --global dotnet-ef --version 8.0.11
# 2. Aplicar as migrations (cria o banco trabalho_dotnet e as tabelas)
dotnet ef database update --project src/Oficina.Infrastructure --startup-project src/Oficina.Web

# 3. Executar a aplicação
dotnet run --project src/Oficina.Web
```

- Interface web (MVC): <http://localhost:5000>
- Swagger (API): <http://localhost:5000/swagger>

As migrations versionadas estão em `src/Oficina.Infrastructure/Migrations`.
Para criar uma nova migration:

```bash
dotnet ef migrations add NomeDaMigration --project src/Oficina.Infrastructure --startup-project src/Oficina.Web
```

## 5. API REST

Ordens de serviço (entidade filha) — rota base `api/OrdensServico`:

| Método | Rota | Retorno |
|---|---|---|
| GET | `/api/OrdensServico` | 200 OK |
| GET | `/api/OrdensServico/{id}` | 200 OK / 404 Not Found |
| POST | `/api/OrdensServico` | 201 Created / 400 Bad Request |
| PUT | `/api/OrdensServico/{id}` | 200 OK / 400 / 404 |
| DELETE | `/api/OrdensServico/{id}` | 204 No Content / 404 |

Veículos (entidade pai, opcional) — `api/veiculos`, com os mesmos verbos.

> Antes de criar uma ordem, cadastre um veículo (pela tela web ou pelo `POST /api/veiculos`).
> Também há um arquivo `requisicoes.http` com todas as requisições prontas.

### Exemplo de POST `/api/OrdensServico`

```json
{
  "descricao": "Troca de óleo e filtro",
  "dataEntrada": "2026-12-15",
  "valor": 250.00,
  "status": "Aberta",
  "veiculoId": 1
}
```

### Exemplo de PUT `/api/OrdensServico/1`

```json
{
  "descricao": "Troca de óleo, filtro e revisão dos freios",
  "dataEntrada": "2026-12-15",
  "valor": 480.00,
  "status": "EmAndamento",
  "veiculoId": 1
}
```

`status` aceita: `Aberta`, `EmAndamento`, `Concluida`.
A `dataEntrada` não pode ser anterior à data atual no momento do cadastro.

### Exemplo de POST `/api/veiculos`

```json
{
  "placa": "ABC1D23",
  "modelo": "Fiat Uno",
  "ano": 2015,
  "proprietario": "João da Silva"
}
```
