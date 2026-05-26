# ===== STAGE 1: Build =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем файлы проекта и восстанавливаем зависимости (кешируется отдельным слоем)
COPY BlazorServer.csproj .
RUN dotnet restore BlazorServer.csproj

# Копируем исходный код и публикуем
COPY . .
RUN dotnet publish BlazorServer.csproj -c Release -o /app/publish --no-restore

# ===== STAGE 2: Runtime (без временных файлов сборки) =====
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Создаём непривилегированного пользователя
RUN adduser --disabled-password --gecos "" appuser && chown -R appuser /app
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

ENTRYPOINT ["dotnet", "BlazorServer.dll"]
