# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY AcceleratedBanking.Api/*.csproj ./AcceleratedBanking.Api/
RUN dotnet restore ./AcceleratedBanking.Api/AcceleratedBanking.Api.csproj

COPY . .
WORKDIR /src/AcceleratedBanking.Api

RUN dotnet publish -c Release -o /app

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .

# Make API listen on port 80
ENV ASPNETCORE_URLS=http://+:80

EXPOSE 80
ENTRYPOINT ["dotnet", "AcceleratedBanking.Api.dll"]
