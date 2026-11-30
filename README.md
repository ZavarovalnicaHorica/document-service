# Document service
this is microservice :)

```
# Add PostgreSQL provider to the Data Access layer
dotnet add DocumentService.DataAccess package Npgsql.EntityFrameworkCore.PostgreSQL

# Add EF Core Design tools to the API project (required for generating migrations)
dotnet add DocumentService.Api package Microsoft.EntityFrameworkCore.Design

# Install the global dotnet-ef tool if you haven't already
dotnet tool install --global dotnet-ef
```
