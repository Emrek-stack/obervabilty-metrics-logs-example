.PHONY: k8s-apply k8s-delete compose-up compose-down kind-load

k8s-apply:
	kubectl apply -f k8s/

k8s-delete:
	kubectl delete -f k8s/ --ignore-not-found

compose-up:
	cd compose && docker compose up -d --build

compose-down:
	cd compose && docker compose down

kind-load:
	kind load docker-image observabilitydemo-api:latest
