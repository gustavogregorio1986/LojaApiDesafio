FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "./LojaApiDesafio/LojaApiDesafio.csproj"
RUN dotnet publish "./LojaApiDesafio/LojaApiDesafio.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LojaApiDesafio.dll"]
