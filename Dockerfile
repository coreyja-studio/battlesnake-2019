# Multi-stage build: .NET 8 SDK to compile, runtime image to serve.
# After applying bs2019.patch the project targets net8.0.

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish BattleSnake.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV PORT=8000
EXPOSE 8000
ENTRYPOINT ["dotnet", "BattleSnake.dll"]
