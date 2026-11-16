# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0-noble AS build
WORKDIR /src

COPY src/CantinaOnline.Domain/*.csproj         src/CantinaOnline.Domain/
COPY src/CantinaOnline.Application/*.csproj    src/CantinaOnline.Application/
COPY src/CantinaOnline.Infrastructure/*.csproj src/CantinaOnline.Infrastructure/
COPY src/CantinaOnline.API/*.csproj            src/CantinaOnline.API/
RUN dotnet restore src/CantinaOnline.API/CantinaOnline.API.csproj

COPY src/ src/
RUN dotnet publish src/CantinaOnline.API/CantinaOnline.API.csproj \
    -c Release -o /app/publish --no-restore

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0-noble AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "CantinaOnline.API.dll"]
