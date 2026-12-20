FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CurrencyAggregator.UserService.Api/CurrencyAggregator.UserService.Api.csproj", "CurrencyAggregator.UserService.Api/"]
COPY ["CurrencyAggregator.UserService.Infrastructure/CurrencyAggregator.UserService.Infrastructure.csproj", "CurrencyAggregator.UserService.Infrastructure/"]
COPY ["CurrencyAggregator.UserService.Application/CurrencyAggregator.UserService.Application.csproj", "CurrencyAggregator.UserService.Application/"]
COPY ["CurrencyAggregator.UserService.Domain/CurrencyAggregator.UserService.Domain.csproj", "CurrencyAggregator.UserService.Domain/"]
COPY ["CurrencyAggregator.Persistence/CurrencyAggregator.Persistence.csproj", "CurrencyAggregator.Persistence/"]
RUN dotnet restore "CurrencyAggregator.UserService.Api/CurrencyAggregator.UserService.Api.csproj"

COPY . .
WORKDIR "/src/CurrencyAggregator.UserService.Api"
RUN dotnet publish "CurrencyAggregator.UserService.Api.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
USER root
RUN apt-get update && apt-get install -y --no-install-recommends libgssapi-krb5-2 && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CurrencyAggregator.UserService.Api.dll"]
