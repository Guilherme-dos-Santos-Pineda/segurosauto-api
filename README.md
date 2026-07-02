# SegurosAuto API

API para cadastro e controle de apólices de seguro automóvel.

## Stack

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core 8 com SQLite
- xUnit nos testes
- Swagger para documentação
- Front-end em HTML/CSS/JS servido pela própria API

## Rodando

Precisa do SDK do .NET 8.

```bash
dotnet run --project src/SegurosAuto.Api
```

O banco SQLite é criado e migrado sozinho na primeira execução, então não precisa instalar nada além do SDK.

- Front-end: http://localhost:5259
- Swagger: http://localhost:5259/swagger

Para rodar os testes:

```bash
dotnet test
```

## Como funciona

- O número da apólice sai no formato `SEG-YYYY-XXXX`, com a sequência reiniciando a cada ano.
- CPF/CNPJ é validado pelos dígitos verificadores e aceita com ou sem máscara.
- A placa aceita o formato antigo (`ABC1234`) e o Mercosul (`ABC1D23`).
- Status pode ser `Ativa`, `Cancelada` ou `Expirada`. Não uso rotina/job para expirar: quando a vigência termina, a apólice já é lida como expirada — o status é calculado na hora.
- A lista de apólices que vencem nos próximos 30 dias é feita com SQL direto (`FromSqlRaw`).

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/apolices` | Lista todas as apólices |
| `GET` | `/api/apolices/{id}` | Busca uma apólice pelo id |
| `GET` | `/api/apolices/vencendo` | Apólices ativas que vencem em até 30 dias |
| `POST` | `/api/apolices` | Cadastra uma apólice |
| `PUT` | `/api/apolices/{id}` | Atualiza uma apólice |
| `PATCH` | `/api/apolices/{id}/cancelar` | Cancela uma apólice ativa |
| `DELETE` | `/api/apolices/{id}` | Remove uma apólice |

Exemplo de cadastro (`POST /api/apolices`):

```json
{
  "cpfCnpj": "529.982.247-25",
  "placaVeiculo": "ABC1D23",
  "valorPremio": 189.90,
  "inicioVigencia": "2026-07-01",
  "fimVigencia": "2027-07-01"
}
```

Há também o arquivo [SegurosAuto.Api.http](src/SegurosAuto.Api/SegurosAuto.Api.http) com as chamadas prontas para testar direto no editor.

## Consulta dos vencimentos (próximos 30 dias)

```sql
SELECT *
FROM Apolices
WHERE Status = 'Ativa'
  AND date(FimVigencia) >= date('now', 'localtime')
  AND date(FimVigencia) <= date('now', 'localtime', '+30 days')
ORDER BY date(FimVigencia)
```

## Organização

```
src/SegurosAuto.Api/
  Controllers/   endpoints
  Services/      regras de negócio
  Data/          DbContext e migrations
  Domain/        entidades
  Dtos/          contratos de entrada/saída
  Validation/    validação de CPF/CNPJ e placa
  Middleware/    tratamento de erros
  wwwroot/       front-end
tests/SegurosAuto.Tests/
```
