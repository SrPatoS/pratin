# Pratin Backend

Backend do projeto Pratin, desenvolvido em .NET com PostgreSQL.

## Pré-requisitos

- .NET SDK (versão mais recente)
- Docker e Docker Compose

## Como rodar o projeto

1. **Subir o Banco de Dados:**
   ```bash
   docker-compose up -d
   ```

2. **Rodar a API:**
   ```bash
   dotnet run
   ```

   A API estará disponível em `https://localhost:5001` (ou a porta configurada no launchSettings).
   Acesse o Swagger em `/swagger`.

## Gerenciamento de Banco de Dados (Migrations)

O projeto utiliza **Entity Framework Core** para gerenciar o banco de dados.

### Criar uma nova Migration
Sempre que você alterar suas classes de entidade (Ex: adicionar uma propriedade em `User.cs` ou criar uma nova tabela), execute:

```bash
dotnet ef migrations add NomeDaSuaMudanca
```
*Exemplo: `dotnet ef migrations add AddUserPhoneNumber`*

### Atualizar o Banco de Dados
Para aplicar as mudanças pendentes no banco de dados rodando no Docker:

```bash
dotnet ef database update
```

### Reverter uma Migration
Caso precise desfazer a última migration (se ainda não foi aplicada em produção):

```bash
dotnet ef database update <NomeDaMigrationAnterior>
dotnet ef migrations remove
```
