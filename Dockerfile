FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/ContactService.Api/ContactService.Api.csproj", "src/ContactService.Api/"]
COPY ["src/ContactService.Core/ContactService.Core.csproj", "src/ContactService.Core/"]
COPY ["src/ContactService.Infrastructure/ContactService.Infrastructure.csproj", "src/ContactService.Infrastructure/"]
RUN dotnet restore "src/ContactService.Api/ContactService.Api.csproj"
COPY . .
RUN dotnet build "src/ContactService.Api/ContactService.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "src/ContactService.Api/ContactService.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ContactService.Api.dll"]
