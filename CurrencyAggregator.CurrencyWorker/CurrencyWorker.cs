using System.Globalization;
using System.Text;
using System.Xml.Serialization;

using CurrencyAggregator.CurrencyWorker.Models;
using CurrencyAggregator.Persistence;
using CurrencyAggregator.Persistence.Entities;

using Microsoft.EntityFrameworkCore;

namespace CurrencyAggregator.CurrencyWorker
{
    public class CurrencyWorker(
    IServiceScopeFactory scopeFactory,
    IHttpClientFactory httpClientFactory,
    ILogger<CurrencyWorker> logger) : BackgroundService
    {
        private const string CbrUrl = "https://cbr.ru/scripts/XML_daily.asp";
        private static readonly CultureInfo RuCulture = CultureInfo.GetCultureInfo("ru-RU");

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await SyncCurrenciesAsync(stoppingToken);

            using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await SyncCurrenciesAsync(stoppingToken);
            }
        }

        private async Task SyncCurrenciesAsync(CancellationToken ct)
        {
            try
            {
                logger.LogInformation("Starting currency rates synchronization from CBR...");

                var client = httpClientFactory.CreateClient("CbrClient");
                var responseBytes = await client.GetByteArrayAsync(CbrUrl, ct);

                var win1251 = Encoding.GetEncoding("windows-1251");
                var xmlContent = win1251.GetString(responseBytes);

                var serializer = new XmlSerializer(typeof(CbrDailyResponse));
                using var reader = new StringReader(xmlContent);

                if (serializer.Deserialize(reader) is not CbrDailyResponse parsedData || parsedData.Valutes.Count == 0)
                {
                    logger.LogWarning("Received empty currency list from CBR.");
                    return;
                }

                using var scope = scopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                var existingCurrencies = await dbContext.Currencies
                    .ToDictionaryAsync(c => c.Name, ct);

                foreach (var item in parsedData.Valutes)
                {
                    if (!decimal.TryParse(item.Value, NumberStyles.Any, RuCulture, out var rawRate) || item.Nominal <= 0)
                    {
                        logger.LogWarning("Failed to parse rate for {Name}: {Value}", item.Name, item.Value);
                        continue;
                    }

                    var ratePerUnit = Math.Round(rawRate / item.Nominal, 4);
                    var currencyName = $"{item.Name} ({item.CharCode})";

                    if (existingCurrencies.TryGetValue(currencyName, out var existing))
                    {
                        existing.Rate = ratePerUnit;
                    }
                    else
                    {
                        dbContext.Currencies.Add(new Currency
                        {
                            Name = currencyName,
                            Rate = ratePerUnit
                        });
                    }
                }

                await dbContext.SaveChangesAsync(ct);
                logger.LogInformation("Successfully synchronized {Count} currencies.", parsedData.Valutes.Count);
            }
            catch (OperationCanceledException)
            {

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while synchronizing currency rates from CBR.");
            }
        }
    }
}