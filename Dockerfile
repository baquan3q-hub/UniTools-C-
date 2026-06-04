# UniTools ASP.NET Core deployment image
# Use this for Render, Railway, Fly.io, VPS, or any Docker-capable host.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY UniTools.csproj ./
RUN dotnet restore

COPY . ./
RUN dotnet publish UniTools.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./

ENTRYPOINT ["dotnet", "UniTools.dll"]
