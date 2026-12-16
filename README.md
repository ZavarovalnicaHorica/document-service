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

take a look at how the project is structured.
there is no way of assigning user role to users or when creating a new account.
when i create account i get assigned cotumer but i cannot report a claim.
write a db script that will add a few managers and users to the database and also add reviews and documents scritps so i can test the application manually
i have a pgsql database on azure with different dbs i  created :
#!/bin/bash

# Ensure required environment variables are set
if [ -z "$RESOURCE_GROUP" ] || [ -z "$SERVER_NAME" ]; then
    echo "Error: RESOURCE_GROUP and SERVER_NAME environment variables must be set."
    exit 1
fi

# List of microservices (using base names without '-service')
services=(
    "document"
    "review"
    "agent"
    "risk"
    "policy"
    "claims"
)

# Environments to create for each service
environments=(
    "staging"
    "prod"
)

```
echo "Creating databases on server '$SERVER_NAME' in resource group '$RESOURCE_GROUP'..."

for service in "${services[@]}"; do
    for env in "${environments[@]}"; do
        db_name="${service}_${env}"
        echo "Creating database: $db_name..."
        
        az postgres flexible-server db create \
            --resource-group "$RESOURCE_GROUP" \
            --server-name "$SERVER_NAME" \
            --name "$db_name" \
            --output none
            
        if [ $? -eq 0 ]; then
            echo "Successfully created: $db_name"
        else
            echo "Failed to create: $db_name (it may already exist)"
        fi
    done
done

echo "All database creation tasks completed!"
```
