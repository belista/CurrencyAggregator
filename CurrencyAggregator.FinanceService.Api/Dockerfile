FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CurrencyAggregator.FinanceService.Api/CurrencyAggregator.FinanceService.Api.csproj", "CurrencyAggregator.FinanceService.Api/"]
COPY ["CurrencyAggregator.FinanceService.Infrastructure/CurrencyAggregator.FinanceService.Infrastructure.csproj", "CurrencyAggregator.FinanceService.Infrastructure/"]
COPY ["CurrencyAggregator.FinanceService.Application/CurrencyAggregator.FinanceService.Application.csproj", "CurrencyAggregator.FinanceService.Application/"]
COPY ["CurrencyAggregator.FinanceService.Domain/CurrencyAggregator.FinanceService.Domain.csproj", "CurrencyAggregator.FinanceService.Domain/"]
COPY ["CurrencyAggregator.Persistence/CurrencyAggregator.Persistence.csproj", "CurrencyAggregator.Persistence/"]
RUN dotnet restore "CurrencyAggregator.FinanceService.Api/CurrencyAggregator.FinanceService.Api.csproj"

COPY . .
WORKDIR "/src/CurrencyAggregator.FinanceService.Api"
RUN dotnet publish "CurrencyAggregator.FinanceService.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
USER root
RUN apt-get update && apt-get install -y --no-install-recommends libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CurrencyAggregator.FinanceService.Api.dll"]
