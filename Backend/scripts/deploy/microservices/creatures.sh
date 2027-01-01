#!/usr/bin/env bash
set -euo pipefail

with_gateway=true

for arg in "$@"; do
    case "$arg" in
        --no-gateway)
            with_gateway=false
            ;;
    esac
done

echo "Building..."

pushd ../../backend

    docker build -f "$creatures_backend_dockerfile" --target runtime -t "$creatures_backend_image" .
    docker build -f "$creatures_migrations_dockerfile" --target migrations -t "$creatures_backend_migrate_image" .

popd


echo "Loading images..."


kind load docker-image "$creatures_backend_image:latest" --name "$RATEL_CLUSTER"
kind load docker-image "$creatures_backend_migrate_image:latest" --name "$RATEL_CLUSTER"


echo "Running migrations..."

kubectl --context "$RATEL_CONTEXT" delete job ratel-migrate-backend-creatures -n ratel-backend --ignore-not-found
kubectl --context "$RATEL_CONTEXT" apply -f ../k8s/backend/microservices/creatures/migrations

kubectl --context "$RATEL_CONTEXT" wait \
    --for=condition=complete \
    job/ratel-migrate-backend-creatures \
    -n ratel-backend \
    --timeout=120s


echo "Initializing users and roles..."

kubectl --context "$RATEL_CONTEXT" delete job "$creatures_backend_init_job" -n ratel-backend --ignore-not-found
kubectl --context "$RATEL_CONTEXT" apply -f "$creatures_backend_init_job_directory"

kubectl --context "$RATEL_CONTEXT" wait \
    --for=condition=complete \
    "job/$creatures_backend_init_job" \
    -n ratel-backend \
    --timeout=120s

echo "Restarting deployment..."

kubectl --context "$RATEL_CONTEXT" apply -f ../k8s/backend/microservices/creatures/instance/configmap.yaml

kubectl --context "$RATEL_CONTEXT" apply \
    -f "$creatures_backend_deployment" \
    -f "$creatures_backend_service"

if [[ "$with_gateway" == true ]]; then
    kubectl --context "$RATEL_CONTEXT" apply -f "$creatures_backend_route"
fi

kubectl --context "$RATEL_CONTEXT" rollout restart deployment "$creatures_backend_deployment_name" -n ratel-backend
kubectl --context "$RATEL_CONTEXT" rollout status deployment "$creatures_backend_deployment_name" -n ratel-backend


exit 0
