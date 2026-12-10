# Oficina Mecânica

## 1. Identificação

Gustavo Henrique Magalhães Caixeta
 Oficina Mecânica (cadastro de veículos e ordens de serviço)

## 2. Comandos de Execução:

1. dotnet restore
2. dotnet ef database update --project src/Oficina.Infrastructure --startup-project src/Oficina.Web
3. dotnet run --project src/Oficina.Web

##3 Exemplo de Requisições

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
