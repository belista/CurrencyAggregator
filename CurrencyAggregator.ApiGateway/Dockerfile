FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CurrencyAggregator.ApiGateway/CurrencyAggregator.ApiGateway.csproj", "CurrencyAggregator.ApiGateway/"]
RUN dotnet restore "CurrencyAggregator.ApiGateway/CurrencyAggregator.ApiGateway.csproj"

COPY . .
WORKDIR "/src/CurrencyAggregator.ApiGateway"
RUN dotnet publish "CurrencyAggregator.ApiGateway.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CurrencyAggregator.ApiGateway.dll"]
