FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY backend/data/Data.Api.csproj backend/data/
RUN dotnet restore backend/data/Data.Api.csproj
COPY backend/data/ backend/data/
RUN dotnet publish backend/data/Data.Api.csproj -c Release -o /app/data

FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS data-runtime
WORKDIR /app
COPY --from=build /app/data .
ENV ASPNETCORE_URLS=http://+:5002
EXPOSE 5002
ENTRYPOINT ["dotnet", "Data.Api.dll"]
