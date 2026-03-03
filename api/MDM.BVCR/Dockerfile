# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["MDM.BVCR/MDM.BVCR.csproj", "MDM.BVCR/"]
COPY ["Libraries/MDM.BVCR.Services/MDM.BVCR.Services.csproj", "Libraries/MDM.BVCR.Services/"]
COPY ["Libraries/MDM.BVCR.Utility/MDM.BVCR.Utility.csproj", "Libraries/MDM.BVCR.Utility/"]
COPY ["Libraries/MDM.BVCR.Core/MDM.BVCR.Core.csproj", "Libraries/MDM.BVCR.Core/"]
COPY ["Libraries/MDM.BVCR.Domain/MDM.BVCR.Domain.csproj", "Libraries/MDM.BVCR.Domain/"]
RUN dotnet restore "./MDM.BVCR/MDM.BVCR.csproj"
COPY . .
WORKDIR "/src/MDM.BVCR"
RUN dotnet build "./MDM.BVCR.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./MDM.BVCR.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MDM.BVCR.dll"]