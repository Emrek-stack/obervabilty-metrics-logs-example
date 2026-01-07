# Observability Demo - How to Run (Kubernetes)

## 1) API image build et
```bash
docker build -f docker/api.Dockerfile -t observabilitydemo-api:latest .
```

## 2) Cluster'a image yukle
Kind:
```bash
kind load docker-image observabilitydemo-api:latest
```

Normal Kubernetes:
```bash
docker tag observabilitydemo-api:latest <registry>/<repo>/observabilitydemo-api:latest
docker push <registry>/<repo>/observabilitydemo-api:latest
```

Kubernetes deployment image'i guncelle:
```bash
kubectl -n observability-demo set image deployment/observabilitydemo-api api=<registry>/<repo>/observabilitydemo-api:latest
```

## 3) Tum manifestleri uygula
```bash
kubectl apply -f k8s/
```

## 4) Port-forward
```bash
kubectl -n observability-demo port-forward svc/observabilitydemo-api 8080:8080
kubectl -n observability-demo port-forward svc/grafana 3000:3000
kubectl -n observability-demo port-forward svc/prometheus 9090:9090
kubectl -n observability-demo port-forward svc/jaeger 16686:16686
```

## 5) Trafik uret
```bash
curl http://localhost:8080/healthz
curl http://localhost:8080/api/hello
curl "http://localhost:8080/api/work?ms=200"
curl http://localhost:8080/api/error
```

## 6) Dogrulama
- Prometheus: http://localhost:9090 -> Status -> Targets -> otel-collector up
- Grafana: http://localhost:3000 (admin/admin) -> Dashboards -> Observability Demo API
- Grafana Logs: Explore -> Loki -> {service_name="observabilitydemo-api"}
- Jaeger: http://localhost:16686

# Optional - Docker Compose

```bash
cd compose
docker compose up -d --build
```

- API: http://localhost:8080
- Grafana: http://localhost:3000
- Prometheus: http://localhost:9090
- Jaeger: http://localhost:16686
