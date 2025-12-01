# ========== STAGE 1: Build ==========
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

# Copia apenas os arquivos .csproj primeiro (para cache eficiente)
COPY ["BancoChu.Api/BancoChu.Api.csproj", "BancoChu.Api/"]
COPY ["BancoChu.Application/BancoChu.Application.csproj", "BancoChu.Application/"]
COPY ["BancoChu.Infrastructure/BancoChu.Infrastructure.csproj", "BancoChu.Infrastructure/"]
COPY ["BancoChu.CrossCutting/BancoChu.CrossCutting.csproj", "BancoChu.CrossCutting/"]
COPY ["BancoChu.Domain/BancoChu.Domain.csproj", "BancoChu.Domain/"]

# Restaura dependências
RUN dotnet restore "BancoChu.Api/BancoChu.Api.csproj"

# Copia o restante do código-fonte
COPY . .

# Ajusta o diretório para o projeto da API
WORKDIR "/src/BancoChu.Api"

# Publica o projeto
RUN dotnet publish "BancoChu.Api.csproj" -c Release -o /app/publish

# ========== STAGE 2: Runtime ==========
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "BancoChu.Api.dll"]
