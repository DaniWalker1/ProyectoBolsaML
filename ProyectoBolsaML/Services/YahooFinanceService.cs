using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ProyectoBolsaML.Models;
using ProyectoBolsaML.Services.Interfaces;

namespace ProyectoBolsaML.Services
{
    public class YahooFinanceService : IStockDataService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<YahooFinanceService> _logger;

        public YahooFinanceService(HttpClient httpClient, ILogger<YahooFinanceService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            if (!_httpClient.DefaultRequestHeaders.UserAgent.Any())
            {
                _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            }
            if (!_httpClient.DefaultRequestHeaders.Accept.Any())
            {
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            }
        }

        public async Task<List<StockData>> GetHistoricalDataAsync(string ticker)
        {
            if (string.IsNullOrWhiteSpace(ticker))
            {
                throw new ArgumentException("El ticker no puede estar vacío.", nameof(ticker));
            }

            var normalizedTicker = ticker.Trim().ToUpperInvariant();
            var encodedTicker = Uri.EscapeDataString(normalizedTicker);
            var url = $"https://query1.finance.yahoo.com/v8/finance/chart/{encodedTicker}?range=1y&interval=1d";

            using var httpResponse = await _httpClient.GetAsync(url);
            if (!httpResponse.IsSuccessStatusCode)
            {
                throw new InvalidOperationException($"Yahoo Finance devolvió HTTP {(int)httpResponse.StatusCode} para el ticker '{normalizedTicker}'.");
            }

            var response = await httpResponse.Content.ReadAsStringAsync();
            var json = JObject.Parse(response);

            var apiError = json["chart"]?["error"]?["description"]?.ToString();
            if (!string.IsNullOrWhiteSpace(apiError))
            {
                throw new InvalidOperationException($"Yahoo Finance reportó un error para '{normalizedTicker}': {apiError}");
            }

            var result = json["chart"]?["result"]?.FirstOrDefault();
            var timestamps = result?["timestamp"]?.ToObject<List<long>>();
            var quote = result?["indicators"]?["quote"]?.FirstOrDefault();

            var open = quote?["open"]?.ToObject<List<float?>>();
            var close = quote?["close"]?.ToObject<List<float?>>();
            var high = quote?["high"]?.ToObject<List<float?>>();
            var low = quote?["low"]?.ToObject<List<float?>>();
            var volume = quote?["volume"]?.ToObject<List<float?>>();

            if (timestamps == null || timestamps.Count == 0 || open == null || close == null || high == null || low == null || volume == null)
            {
                throw new InvalidOperationException($"No se encontraron datos históricos válidos para el ticker '{normalizedTicker}'.");
            }

            var historicalData = new List<StockData>(timestamps.Count);
            var count = new[] { timestamps.Count, open.Count, close.Count, high.Count, low.Count, volume.Count }.Min();

            for (int i = 0; i < count; i++)
            {
                if (close[i] == null) continue;

                var date = DateTimeOffset.FromUnixTimeSeconds(timestamps[i]).DateTime;
                historicalData.Add(new StockData
                {
                    Date = date,
                    Open = open[i] ?? 0,
                    Close = close[i] ?? 0,
                    High = high[i] ?? 0,
                    Low = low[i] ?? 0,
                    Volume = volume[i] ?? 0
                });
            }

            if (historicalData.Count == 0)
            {
                throw new InvalidOperationException($"El historial de precios está vacío para el ticker '{normalizedTicker}'.");
            }

            CalculateIndicators(historicalData);

            return historicalData;
        }

        private void CalculateIndicators(List<StockData> data)
        {
            if (data.Count >= 50)
            {
                for (int i = 49; i < data.Count; i++)
                {
                    data[i].SMA50 = data.Skip(i - 49).Take(50).Average(d => d.Close);
                }
            }

            if (data.Count < 15) return;
            double gain = 0, loss = 0;

            for (int i = 1; i <= 14; i++)
            {
                float diff = data[i].Close - data[i - 1].Close;
                if (diff >= 0) gain += diff;
                else loss -= diff;
            }
            gain /= 14;
            loss /= 14;
            data[14].RSI = loss == 0 ? 100 : (float)(100 - (100 / (1 + (gain / loss))));

            for (int i = 15; i < data.Count; i++)
            {
                float diff = data[i].Close - data[i - 1].Close;
                float currentGain = diff >= 0 ? diff : 0;
                float currentLoss = diff < 0 ? -diff : 0;

                gain = ((gain * 13) + currentGain) / 14;
                loss = ((loss * 13) + currentLoss) / 14;

                data[i].RSI = loss == 0 ? 100 : (float)(100 - (100 / (1 + (gain / loss))));
            }
        }

        public async Task<float?> GetCurrentWorldStabilityVixAsync()
        {
            try
            {
                const string url = "https://query1.finance.yahoo.com/v8/finance/chart/%5EVIX?range=1d&interval=1d";
                using var httpResponse = await _httpClient.GetAsync(url);
                if (!httpResponse.IsSuccessStatusCode)
                {
                    _logger.LogWarning("No se pudo obtener el índice VIX: HTTP {StatusCode}.", (int)httpResponse.StatusCode);
                    return null;
                }

                var response = await httpResponse.Content.ReadAsStringAsync();
                var json = JObject.Parse(response);
                var close = json["chart"]?["result"]?.FirstOrDefault()?["indicators"]?["quote"]?.FirstOrDefault()?["close"]?.ToObject<List<float?>>();
                var latestVix = close?.LastOrDefault(c => c != null);

                if (latestVix == null)
                {
                    _logger.LogWarning("La respuesta de Yahoo Finance para VIX no incluyó un precio de cierre válido.");
                }

                return latestVix;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al consultar el índice VIX en Yahoo Finance.");
                return null;
            }
        }
    }
}
