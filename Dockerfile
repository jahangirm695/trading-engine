FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/TradingEngine.Api/TradingEngine.Api.csproj", "src/TradingEngine.Api/"]
COPY ["src/TradingEngine.Application/TradingEngine.Application.csproj", "src/TradingEngine.Application/"]
COPY ["src/TradingEngine.Domain/TradingEngine.Domain.csproj", "src/TradingEngine.Domain/"]
COPY ["src/TradingEngine.Infrastructure/TradingEngine.Infrastructure.csproj", "src/TradingEngine.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/TradingEngine.Api/TradingEngine.Api.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/src/TradingEngine.Api"
RUN dotnet build "TradingEngine.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TradingEngine.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TradingEngine.Api.dll"]
