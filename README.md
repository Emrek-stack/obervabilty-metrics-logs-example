# Observability Demo (.NET + OpenTelemetry + Kubernetes)

End-to-end demo showing traces, metrics, and logs from an ASP.NET Core API routed through the OpenTelemetry Collector into Prometheus, Loki, and Jaeger, with Grafana pre-provisioned to visualize everything.

## Architecture

- API → OpenTelemetry Collector (OTLP)
- Collector → Prometheus (metrics), Loki (logs), Jaeger (traces)
- Grafana → Prometheus + Loki + Jaeger datasources

## Prerequisites

- .NET 8 SDK (for local builds)
- Docker
- Kubernetes: kind or minikube
- kubectl

## Quick Start (Kubernetes)

### 1) Build the API image

```bash
cd /Users/emre/Projects/observability

docker build -f docker/api.Dockerfile -t observabilitydemo-api:latest .
```

### 2) Load the image into your cluster

Kind:
```bash
kind load docker-image observabilitydemo-api:latest
```

Minikube:
```bash
minikube image load observabilitydemo-api:latest
```

### 3) Deploy everything

```bash
kubectl apply -f k8s/
```

### 4) Port-forward core UIs

```bash
kubectl -n observability-demo port-forward svc/observabilitydemo-api 8080:8080
kubectl -n observability-demo port-forward svc/grafana 3000:3000
kubectl -n observability-demo port-forward svc/prometheus 9090:9090
kubectl -n observability-demo port-forward svc/jaeger 16686:16686
```

Grafana login: `admin / admin`

### 5) Generate traffic

```bash
curl http://localhost:8080/healthz
curl http://localhost:8080/api/hello
curl "http://localhost:8080/api/work?ms=200"
curl http://localhost:8080/api/error
```

### 6) Verify signals

- **Prometheus**: open `http://localhost:9090` → Status → Targets → `otel-collector` should be up
- **Grafana Metrics**: open `http://localhost:3000` → Dashboards → `Observability Demo` → `Observability Demo API`
- **Grafana Logs**: Explore → datasource `Loki` → query `{service_name="observabilitydemo-api"}`
- **Traces**: open `http://localhost:16686` or Grafana Explore with datasource `Jaeger`

## Quick Start (Docker Compose)

```bash
cd /Users/emre/Projects/observability/compose

docker compose up -d --build
```

Open:
- API: http://localhost:8080
- Grafana: http://localhost:3000
- Prometheus: http://localhost:9090
- Jaeger: http://localhost:16686

## Configuration Notes

- OTLP endpoint for the API is set via `OTEL_EXPORTER_OTLP_ENDPOINT`.
- Service metadata uses `OTEL_SERVICE_NAME` and `OTEL_RESOURCE_ATTRIBUTES`.
- The OpenTelemetry Collector exposes Prometheus metrics on `:9464`.

## Folder Layout

```
/Users/emre/Projects/observability
  src/ObservabilityDemo.Api
  docker
  k8s
  compose
```
