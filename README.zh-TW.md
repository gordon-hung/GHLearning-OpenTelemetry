# ghlearning-opentelemetry-sample

[![.NET](https://github.com/gordon-hung/ghlearning-opentelemetry-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-opentelemetry-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-opentelemetry-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-opentelemetry-sample)

[English](README.md) | **繁體中文**

OpenTelemetry 是一組 API、SDK 與工具，用來檢測、產生、收集並匯出遙測資料（指標、記錄與追蹤），協助分析軟體的效能與行為。

本儲存庫包含一個 ASP.NET Core 範例應用程式（`GHLearning.OpenTelemetrySample`），以及一套 Docker Compose 環境：透過 **OpenTelemetry Collector** 接收遙測資料，再分送到多個後端。

## 架構

![OpenTelemetry 架構](Images/OpenTelemetry.png)

應用程式以 OTLP/gRPC（`UseOtlpExporter`）將記錄、指標與追蹤匯出到 collector。`otel-collector/otel-collector-config.yaml` 中的管線如下：

| 訊號 | Collector exporter |
|---|---|
| 追蹤 | Jaeger、Tempo |
| 記錄 | Seq、Loki、Fluent Bit、Elasticsearch |
| 指標 | Prometheus（由 `8889` 抓取）、`debug` |

應用程式加入 ASP.NET Core、HttpClient、EF Core、runtime 與 process 檢測，並提供 Correlation ID（`CorrelationId` 套件、`CorrelationMiddleware`）與 `TraceMiddleware`。

## 以 Docker 執行

```sh
docker compose up -d --build
```

![Docker](Images/Docker.png)

| 服務 | 網址 |
|---|---|
| 應用程式（Swagger） | http://localhost:8080/swagger |
| Jaeger | http://localhost:16686 |
| Kibana | http://localhost:5601 |
| Seq | http://localhost:8081 |
| Grafana（Loki、Tempo） | http://localhost:3000 |
| Prometheus | http://localhost:9090 |
| cAdvisor | http://localhost:8090 |
| Gatus | http://localhost:8088 |

Compose 也會啟動 collector（`4317` gRPC、`4318` HTTP）、Elasticsearch、Fluent Bit 與 Node Exporter。Grafana 的資料來源與儀表板（`grafana/dashboards/`）由 `grafana/` 自動佈建。Tempo 也會把服務關係圖與 span 指標寫入 Prometheus。

Jaeger 使用 v2 單一映像（`jaegertracing/jaeger`），設定檔為 `jaeger/config.yaml`，以 Elasticsearch 儲存。Seq 啟動時不需登入（`SEQ_FIRSTRUN_NOAUTHENTICATION`），僅供本機使用。

> **升級既有環境：** Elasticsearch 9 無法直接開啟 8.16 寫入的資料。請用 `docker compose down -v` 移除舊的 volume（會刪除所有已儲存的遙測資料），或先啟動一次 Elasticsearch 8.19 再升到 9。原本的 `jaeger-collector` 與 `jaeger-query` 容器已由 `jaeger` 取代，執行 `docker compose up` 時加上 `--remove-orphans` 即可清除。

### 應用程式

![Swagger](Images/Swagger.png)

端點：`GET /api/WeatherForecast`、`GET /api/Info`、`/live`、`/healthz`、`/scalar/v1`。

### Jaeger
![Jaeger](Images/Jaeger.png)

### Kibana
![Kibana](Images/Kibana.png)

### Seq
![Seq](Images/Seq.png)

### Loki
![Loki](Images/Loki.png)

### cAdvisor
![cAdvisor](Images/Cadvisor.png)

### Gatus
![Gatus](Images/Gatus.png)

## 本機執行

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)。將 `appsettings.json` 中的 `OtelExporterOtlpEndpoint` 指向執行中的 collector。

```bash
dotnet test
dotnet run --project src/GHLearning.OpenTelemetrySample
```

執行測試不需要 collector：應用程式在記憶體內執行，並關閉 OpenTelemetry 匯出。

### Vue 前端

`vue-opentelemetry-sample` 是 Vue 3 應用程式，會把瀏覽器的追蹤送到 `http://localhost:4318` 的 collector。Collector 只接受來自 `http://localhost:8082` 的瀏覽器請求，頁面則呼叫 `https://localhost:7266` 的 API。

```bash
cd vue-opentelemetry-sample
npm install
npm run serve -- --port 8082
```

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
