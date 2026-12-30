# 📈 Evaluador de Acciones con Inteligencia Artificial

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4.svg?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![CI](https://github.com/DaniWalker1/ProyectoBolsaML/actions/workflows/ci.yml/badge.svg)](https://github.com/DaniWalker1/ProyectoBolsaML/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Una aplicación web Full-Stack desarrollada en **C# y .NET 8** diseñada para el análisis técnico y predictivo del mercado de valores. Utiliza modelos de Machine Learning para pronosticar precios, detectar anomalías estadísticas y evaluar la estabilidad global del mercado en tiempo real.

> **⚠️ Aviso importante (Disclaimer financiero):** Este proyecto tiene fines estrictamente educativos y de portafolio técnico. Las proyecciones generadas por los modelos estadísticos (SSA / `DetectIidSpike`) **no constituyen asesoría financiera ni recomendaciones de inversión**.

## Características Principales

* **Pronóstico de Series Temporales (Forecasting):** Proyecta el precio de cierre a 1 semana, 15 días o 1 mes hacia el futuro utilizando el algoritmo SSA (*Singular Spectrum Analysis*) de **ML.NET**.
* **Detección de Anomalías:** Escanea el historial de precios con algoritmos de Machine Learning (`DetectIidSpike`) para alertar sobre comportamientos irracionales o picos estadísticos inusuales en el mercado.
* **Termómetro de Estabilidad Global:** Se conecta en tiempo real al índice VIX (Índice del Miedo de Chicago) para evaluar el sentimiento macroeconómico y el nivel de pánico o confianza en los mercados mundiales (muestra `N/D` si el proveedor no responde en lugar de ocultar el fallo).
* **Indicadores Técnicos (Trading):** Calcula y grafica automáticamente la Media Móvil Simple de 50 días (SMA50) y el Índice de Fuerza Relativa de 14 días (RSI).
* **Data Pipeline Automatizado:** Extrae el histórico de 1 año consumiendo la API pública de Yahoo Finance con validación de estado HTTP y estructura JSON, soportando tickers de la Bolsa Mexicana de Valores (BMV) y mercados globales (SIC/Wall Street).
* **Dashboard Interactivo:** Interfaz gráfica responsiva utilizando **Chart.js** con múltiples ejes Y para visualizar precios, predicciones e indicadores técnicos de forma simultánea.
* **Preparado para Tiempo Real:** Infraestructura base de **SignalR** (WebSockets) configurada para recibir actualizaciones de precios en vivo (*push notifications*).

## Stack Tecnológico

* **Backend:** C#, ASP.NET Core MVC (.NET 8)
* **Inteligencia Artificial:** Microsoft.ML, Microsoft.ML.TimeSeries, Microsoft.ML.FastTree
* **Ingesta de Datos:** HttpClient, Newtonsoft.Json (Yahoo Finance API)
* **Frontend:** HTML5, Bootstrap 5 (solo artefactos minificados), Chart.js
* **Telemetría / Tiempo Real:** SignalR

## Arquitectura

```text
ProyectoBolsaML/
├── Controllers/
│   └── HomeController.cs            # Orquestación de consultas, indicadores y ViewModel
├── Hubs/
│   └── StockHub.cs                  # Hub SignalR para actualizaciones en tiempo real
├── Interfaces/
│   ├── IMLPredictionService.cs      # Contrato de evaluación ML.NET
│   └── IStockDataService.cs         # Contrato de obtención de precios e índice VIX
├── Models/
│   ├── StockData.cs                 # Serie histórica y métricas técnicas (SMA50, RSI)
│   └── StockPrediction.cs           # Resultado del pronóstico, anomalías y VIX
├── Services/
│   ├── MLPredictionService.cs       # Pronóstico SSA y detección de anomalías
│   └── YahooFinanceService.cs       # Cliente HTTP validado hacia Yahoo Finance
└── Views/                           # Vistas Razor + Chart.js + cliente SignalR
```

## Instalación y Ejecución

1. Clona este repositorio en tu máquina local.
2. Abre la solución (`ProyectoBolsaML.sln`) en Visual Studio 2022 o ejecuta con la CLI de .NET:

```powershell
dotnet restore ProyectoBolsaML.sln
dotnet run --project ProyectoBolsaML\ProyectoBolsaML.csproj
```

3. Ingresa un ticker válido (ej. `VOO`, `AAPL`, `AMXL.MX`, `CEMEXCPO.MX`) en la barra de búsqueda y haz clic en "Analizar".

> *Nota:* Al ser una aplicación ASP.NET Core MVC con backend en tiempo de ejecución, requiere hospedaje .NET (no es compatible con GitHub Pages estático).

## Licencia

Distribuido bajo la licencia **MIT**. Consulta el archivo [LICENSE](LICENSE) para más detalles.

Desarrollado por **DaniWalker1** (2026).
