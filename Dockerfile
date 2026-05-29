# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["lightandvibe-api-gateway.csproj", "./"]
RUN dotnet restore "lightandvibe-api-gateway.csproj"
COPY . .
RUN dotnet publish "lightandvibe-api-gateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---- runtime ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# EasyPanel cuida do proxy/HTTPS; o container escuta em HTTP na 8080.
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "LightAndVibe.ApiGateway.dll"]
