# InventoryApi (ASP.NET Core Web API) - ADO.NET (SQL Server)

**Descrição**
API simples de controle de produtos/estoque usando ADO.NET com System.Data.SqlClient - sem Entity Framework.

**Como usar**
1. Atualize a connection string em `appsettings.json`.
2. Crie o banco executando `sql/create_tables.sql`.
3. No terminal, execute:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
4. A API estará disponível em `https://localhost:5001` (ou porta mostrada).

**Endpoints**
- GET /api/products
- GET /api/products/{id}
- POST /api/products
- PUT /api/products/{id}
- DELETE /api/products/{id}
