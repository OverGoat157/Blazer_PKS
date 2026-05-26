# ===== STAGE 1: Build BlazorClient WASM =====
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY BlazorClient.csproj .
RUN dotnet restore BlazorClient.csproj

COPY . .
RUN dotnet publish BlazorClient.csproj -c Release -o /app/publish --no-restore

# ===== STAGE 2: Serve static files via Nginx =====
FROM nginx:alpine AS runtime

# Удаляем дефолтный конфиг Nginx
RUN rm /etc/nginx/conf.d/default.conf

# Копируем наш конфиг
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Копируем собранные WASM-файлы
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
