# PlataformaDigital.API

API REST para gerenciamento de assinantes de uma plataforma digital.

## Pré-requisitos

- .NET 8 SDK
- Docker e Docker Compose

## Execução

### 1. Subir o banco de dados

```bash
docker-compose up -d
```

Aguarde alguns segundos para o SQL Server iniciar. A senha do banco é `PlataformaDigital@123`.

### 2. Executar a API

```bash
dotnet run --project "1 - PRESENTATION/PlataformaDigital.API"
```

A API estará disponível em `https://localhost:5001` (ou porta exibida no terminal). As migrations são aplicadas automaticamente na inicialização.

### 3. Executar os testes

```bash
dotnet test
```

## Principais Endpoints

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | /api/assinantes | Criar novo assinante |
| GET | /api/assinantes | Listar assinantes ativos |
| GET | /api/assinantes/{id} | Visualizar assinante ativo |
| PUT | /api/assinantes/{id} | Editar assinante ativo |
| PATCH | /api/assinantes/{id}/desativar | Desativar assinante |
| DELETE | /api/assinantes/{id} | Excluir assinante |

## Exemplo de requisição - Criar assinante

```json
POST /api/assinantes
{
  "nomeCompleto": "João da Silva",
  "email": "joao@exemplo.com",
  "dataInicioAssinatura": "2024-01-15T00:00:00Z",
  "plano": 1,
  "valorMensal": 29.90
}
```

Plano: 1 = Básico, 2 = Padrão, 3 = Premium

## Connection String

```
Server=localhost,1433;Database=PlataformaDigital;User Id=sa;Password=PlataformaDigital@123;TrustServerCertificate=True;
```
