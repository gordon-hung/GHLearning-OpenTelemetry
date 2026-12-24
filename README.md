# ghlearning-opentelemetry-sample

[![.NET](https://github.com/gordon-hung/ghlearning-opentelemetry-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-opentelemetry-sample/actions/workflows/dotnet.yml) [![codecov](https://codecov.io/github/gordon-hung/ghlearning-opentelemetry-sample/graph/badge.svg)](https://codecov.io/github/gordon-hung/ghlearning-opentelemetry-sample)

**English** | [繁體中文](README.zh-TW.md)

OpenTelemetry is a collection of APIs, SDKs and tools. Use it to instrument, generate, collect and export telemetry data (metrics, logs and traces) to help you analyse your software's performance and behaviour.

This repository contains an ASP.NET Core sample app (`GHLearning.OpenTelemetrySample`) and a Docker Compose stack that receives its telemetry through an **OpenTelemetry Collector** and fans it out to several back ends.

## Architecture

![OpenTelemetry infrastructure](Images/OpenTelemetry.png)

The app exports logs, metrics and traces over OTLP/gRPC (`UseOtlpExporter`) to the collector. The collector pipelines in `otel-collector/otel-collector-config.yaml` are:

| Signal | Collector exporters |
|---|---|
| Traces | Jaeger, Tempo |
| Logs | Seq, Loki, Fluent Bit, Elasticsearch |
| Metrics | Prometheus (scraped on `8889`), `debug` |

The app adds ASP.NET Core, HttpClient, EF Core, runtime and process instrumentation, plus correlation IDs (`CorrelationId` package, `CorrelationMiddleware`) and a `TraceMiddleware`.

## Run with Docker

```sh
docker compose up -d --build
```

![Docker](Images/Docker.png)

| Service | URL |
|---|---|
| App (Swagger) | http://localhost:8080/swagger |
| Jaeger | http://localhost:16686 |
| Kibana | http://localhost:5601 |
| Seq | http://localhost:8081 |
| Grafana (Loki, Tempo) | http://localhost:3000 |
| Prometheus | http://localhost:9090 |
| cAdvisor | http://localhost:8090 |
| Gatus | http://localhost:8088 |

The compose file also starts the collector (`4317` gRPC, `4318` HTTP), Elasticsearch, Fluent Bit and Node Exporter. Grafana data sources and dashboards (`grafana/dashboards/`) are provisioned from `grafana/`. Tempo also writes service-graph and span metrics to Prometheus.

Jaeger runs as the single v2 image (`jaegertracing/jaeger`), configured in `jaeger/config.yaml` with Elasticsearch as storage. Seq starts without authentication (`SEQ_FIRSTRUN_NOAUTHENTICATION`), for local use only.

> **Upgrading an existing environment:** Elasticsearch 9 cannot open data written by 8.16. Either remove the old volumes with `docker compose down -v` (this deletes all stored telemetry), or start Elasticsearch 8.19 once before moving to 9. The former `jaeger-collector` and `jaeger-query` containers are replaced by `jaeger`; add `--remove-orphans` to `docker compose up` to clean them up.

### App

![Swagger](Images/Swagger.png)

Endpoints: `GET /api/WeatherForecast`, `GET /api/Info`, `/live`, `/healthz`, `/scalar/v1`.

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

## Run locally

Prerequisite: [.NET 11 SDK](https://dotnet.microsoft.com/download). Set `OtelExporterOtlpEndpoint` in `appsettings.json` to a running collector.

```bash
dotnet test
dotnet run --project src/GHLearning.OpenTelemetrySample
```

No collector is needed for the tests: the app runs in memory with the OpenTelemetry exporters turned off.

### Vue front end

`vue-opentelemetry-sample` is a Vue 3 app that sends browser traces to the collector at `http://localhost:4318`. The collector only accepts browser requests from `http://localhost:8082`, and the page calls the API at `https://localhost:7266`.

```bash
cd vue-opentelemetry-sample
npm install
npm run serve -- --port 8082
```

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
