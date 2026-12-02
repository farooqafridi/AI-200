
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY . .

RUN dotnet restore WebApplication1/WebApplication1.csproj

RUN dotnet publish WebApplication1/WebApplication1.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ExternalApi__BaseUrl=https://api.production.com
ENV FeatureFlags__EnableNewCheckout=true
ENV Logging__LogLevel__Default=Information

COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "WebApplication1.dll"]
