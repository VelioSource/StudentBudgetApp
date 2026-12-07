# Stage 1: build the API with the full .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# First only the project files, so "restore" is cached when only code changes
COPY StudentBudgetApp.Core/StudentBudgetApp.Core.csproj StudentBudgetApp.Core/
COPY StudentBudgetApp.Api/StudentBudgetApp.Api.csproj StudentBudgetApp.Api/
RUN dotnet restore StudentBudgetApp.Api/StudentBudgetApp.Api.csproj

# Then the code, and publish a release build
COPY StudentBudgetApp.Core/ StudentBudgetApp.Core/
COPY StudentBudgetApp.Api/ StudentBudgetApp.Api/
RUN dotnet publish StudentBudgetApp.Api/StudentBudgetApp.Api.csproj -c Release -o /app/publish

# Stage 2: run it with only the small ASP.NET runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "StudentBudgetApp.Api.dll"]