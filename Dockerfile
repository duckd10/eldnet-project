FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY EquipmentBorrowing/EquipmentBorrowing.csproj EquipmentBorrowing/
RUN dotnet restore EquipmentBorrowing/EquipmentBorrowing.csproj

COPY EquipmentBorrowing/ EquipmentBorrowing/
RUN dotnet publish EquipmentBorrowing/EquipmentBorrowing.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["sh", "-c", "dotnet EquipmentBorrowing.dll --urls http://0.0.0.0:${PORT:-8080}"]
