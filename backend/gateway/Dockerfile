FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY backend/gateway/Gateway.Api.csproj backend/gateway/
RUN dotnet restore backend/gateway/Gateway.Api.csproj
COPY backend/gateway/ backend/gateway/
RUN dotnet publish backend/gateway/Gateway.Api.csproj -c Release -o /app/gateway

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS gateway-runtime
WORKDIR /app
COPY --from=build /app/gateway .
ENV ASPNETCORE_URLS=http://+:5001
EXPOSE 5001
ENTRYPOINT ["dotnet", "Gateway.Api.dll"]
