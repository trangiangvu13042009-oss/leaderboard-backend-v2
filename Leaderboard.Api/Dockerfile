# Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Leaderboard.Api.csproj", "./"]
RUN dotnet restore "Leaderboard.Api.csproj"
COPY . .
RUN dotnet publish "Leaderboard.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
ENTRYPOINT ["sh", "-c", "dotnet Leaderboard.Api.dll --urls http://0.0.0.0:${PORT:-10000}"]
