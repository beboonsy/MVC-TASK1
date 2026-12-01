# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["HealthCare.PL/HealthCare.PL.csproj", "HealthCare.PL/"]
COPY ["HealthCare.BLL/HealthCare.BLL.csproj", "HealthCare.BLL/"]
COPY ["HealthCare.DAL/HealthCare.DAL.csproj", "HealthCare.DAL/"]
RUN dotnet restore "./HealthCare.PL/HealthCare.PL.csproj"
COPY . .
WORKDIR "/src/HealthCare.PL"
RUN dotnet build "./HealthCare.PL.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./HealthCare.PL.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HealthCare.PL.dll"]
