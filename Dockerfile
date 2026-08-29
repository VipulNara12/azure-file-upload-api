# =========================
# Stage 1 - Build
# =========================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file
COPY ["UploadFile.csproj", "./"]

# Restore dependencies
RUN dotnet restore "UploadFile.csproj"

# Copy remaining files
COPY . .

# Build application
RUN dotnet build "UploadFile.csproj" -c Release -o /app/build


# =========================
# Stage 2 - Publish
# =========================
FROM build AS publish

RUN dotnet publish "UploadFile.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


# =========================
# Stage 3 - Runtime
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=publish /app/publish .

# Application listens on port 8080
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "UploadFile.dll"]