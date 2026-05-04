# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug config)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 5136
ENV ASPNETCORE_URLS=http://+:5136


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["BookNest.API/BookNest.API.csproj", "BookNest.API/"]
COPY ["BookNest.Application/BookNest.Application.csproj", "BookNest.Application/"]
COPY ["BookNest.Infrastructure/BookNest.Infrastructure.csproj", "BookNest.Infrastructure/"]
COPY ["BookNest.Domain/BookNest.Domain.csproj", "BookNest.Domain/"]
RUN dotnet restore "./BookNest.API/BookNest.API.csproj"
COPY . .
WORKDIR "/src/BookNest.API"
RUN dotnet build "./BookNest.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./BookNest.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BookNest.API.dll"]
