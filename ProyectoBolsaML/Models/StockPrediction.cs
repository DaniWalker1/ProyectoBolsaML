using Microsoft.ML.Data;

namespace ProyectoBolsaML.Models
{
    public class StockForecast
    {
        public float[] ForecastedClosePrices { get; set; } = Array.Empty<float>();
    }

    public class AnomalyResult
    {
        [VectorType(3)]
        public double[] AnomalyVector { get; set; } = Array.Empty<double>();
    }

    public class StockPrediction
    {
        public string Action { get; set; } = string.Empty;
        public float[] ForecastedPrices { get; set; } = Array.Empty<float>();
        public float ExpectedGrowthPercentage { get; set; }
        public int HorizonDays { get; set; }

        public bool IsAnomalyDetected { get; set; }
        public float? GlobalVolatilityVIX { get; set; }
        public string GlobalStabilityStatus { get; set; } = string.Empty;
    }
}