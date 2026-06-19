# =========================
# FRONTEND BUILD (Angular)
# =========================
FROM node:20 AS frontend-build
WORKDIR /frontend

COPY MedicalServicePlatform-ui/package*.json ./
RUN npm install

COPY MedicalServicePlatform-ui/ .
RUN npm run build --configuration production


# =========================
# BACKEND BUILD (.NET)
# =========================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS backend-build
WORKDIR /src

COPY MedicalServicePlatform/*.csproj ./MedicalServicePlatform/
RUN dotnet restore MedicalServicePlatform/MedicalServicePlatform.csproj

COPY MedicalServicePlatform/ ./MedicalServicePlatform/
RUN dotnet publish MedicalServicePlatform/MedicalServicePlatform.csproj -c Release -o /out


# =========================
# FINAL RUNTIME
# =========================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# backend
COPY --from=backend-build /out .

# frontend (serve via backend or static folder)
COPY --from=frontend-build /frontend/dist/ /app/wwwroot

EXPOSE 80

ENTRYPOINT ["dotnet", "MedicalServicePlatform.dll"]
