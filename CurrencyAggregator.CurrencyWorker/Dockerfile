FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CurrencyAggregator.CurrencyWorker/CurrencyAggregator.CurrencyWorker.csproj", "CurrencyAggregator.CurrencyWorker/"]
COPY ["CurrencyAggregator.Persistence/CurrencyAggregator.Persistence.csproj", "CurrencyAggregator.Persistence/"]
RUN dotnet restore "CurrencyAggregator.CurrencyWorker/CurrencyAggregator.CurrencyWorker.csproj"

COPY . .
WORKDIR "/src/CurrencyAggregator.CurrencyWorker"
RUN dotnet publish "CurrencyAggregator.CurrencyWorker.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
USER root
RUN apt-get update && apt-get install -y --no-install-recommends libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CurrencyAggregator.CurrencyWorker.dll"]