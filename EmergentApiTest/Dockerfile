FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["EmergentApiTest/EmergentApiTest.csproj", "EmergentApiTest/"]
RUN dotnet restore "EmergentApiTest/EmergentApiTest.csproj"
COPY . .
WORKDIR "/src/EmergentApiTest"
RUN dotnet build "./EmergentApiTest.csproj" -c $BUILD_CONFIGURATION -r linux-x64 -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EmergentApiTest.csproj" -c $BUILD_CONFIGURATION -r linux-x64 -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Development
ENTRYPOINT ["dotnet", "EmergentApiTest.dll"]
