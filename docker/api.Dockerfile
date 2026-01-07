FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/ObservabilityDemo.Api/ObservabilityDemo.Api.csproj src/ObservabilityDemo.Api/
RUN dotnet restore src/ObservabilityDemo.Api/ObservabilityDemo.Api.csproj
COPY src/ObservabilityDemo.Api/ src/ObservabilityDemo.Api/
RUN dotnet publish src/ObservabilityDemo.Api/ObservabilityDemo.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
RUN useradd -u 10001 -r -g root appuser
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER 10001
ENTRYPOINT ["dotnet", "ObservabilityDemo.Api.dll"]
