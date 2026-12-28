FROM node:24-alpine AS frontend
WORKDIR /src/FrontendWeb
COPY FrontendWeb/package.json FrontendWeb/package-lock.json ./
RUN npm ci
COPY FrontendWeb/ ./
ARG VITE_DEMO_MODE=true
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0.302 AS backend
WORKDIR /src
COPY global.json Directory.Build.props ./
COPY BackendApi/BackendApi.csproj BackendApi/
RUN dotnet restore BackendApi/BackendApi.csproj
COPY BackendApi/ BackendApi/
RUN dotnet publish BackendApi/BackendApi.csproj -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16
WORKDIR /app
COPY --from=backend /app/publish ./
COPY --from=frontend /src/FrontendWeb/dist ./wwwroot
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000
ENTRYPOINT ["dotnet", "BackendApi.dll"]
