# Build context: repository root (.)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files first so NuGet restore layer is cached
COPY DocumentService.Core/DocumentService.Core.csproj DocumentService.Core/
COPY DocumentService.DataAccess/DocumentService.DataAccess.csproj DocumentService.DataAccess/
COPY DocumentService.Logic/DocumentService.Logic.csproj DocumentService.Logic/
COPY DocumentService.Api/DocumentService.Api.csproj DocumentService.Api/

RUN dotnet restore DocumentService.Api/DocumentService.Api.csproj

# Copy the rest of the source and publish
COPY . .
RUN dotnet publish DocumentService.Api/DocumentService.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER app
ENTRYPOINT ["dotnet", "DocumentService.Api.dll"]