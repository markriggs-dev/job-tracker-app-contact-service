FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/ContactService.Api/ContactService.Api.csproj", "src/ContactService.Api/"]
COPY ["src/ContactService.Core/ContactService.Core.csproj", "src/ContactService.Core/"]
COPY ["src/ContactService.Infrastructure/ContactService.Infrastructure.csproj", "src/ContactService.Infrastructure/"]
RUN dotnet restore "src/ContactService.Api/ContactService.Api.csproj"

COPY . .
RUN dotnet publish "src/ContactService.Api/ContactService.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_HTTP_PORTS=8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ContactService.Api.dll"]
