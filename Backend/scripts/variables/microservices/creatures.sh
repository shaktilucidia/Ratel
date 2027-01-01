#!/usr/bin/env bash
set -euo pipefail


# Constants
backend_prod_dockerfile=docker/creatures/dockerfile
backend_e2e_dockerfile=docker/creatures/dockerfile

backend_prod_image=ratel_backend_creatures
backend_e2e_image=ratel_backend_creatures_e2e

backend_migrations_image=ratel_migrate_backend_creatures

backend_prod_init_job=ratel-backend-init-creatures
backend_e2e_init_job=ratel-backend-e2e-init-creatures

backend_prod_init_job_directory=../k8s/backend/microservices/creatures/init/production
backend_e2e_init_job_directory=../k8s/backend/microservices/creatures/init/e2e

backend_prod_depolyment=../k8s/backend/microservices/creatures/instance/production/deployment.yaml
backend_e2e_depolyment=../k8s/backend/microservices/creatures/instance/e2e/deployment.yaml

backend_prod_depolyment_name=ratel-backend-creatures
backend_e2e_depolyment_name=ratel-backend-creatures-e2e

backend_prod_service=../k8s/backend/microservices/creatures/instance/production/service.yaml
backend_e2e_service=../k8s/backend/microservices/creatures/instance/e2e/service.yaml

backend_prod_route=../k8s/backend/microservices/creatures/instance/production/http-route.yaml
backend_e2e_route=../k8s/backend/microservices/creatures/instance/e2e/http-route.yaml


with_e2e_mode=false

for arg in "$@"; do
    case "$arg" in
        --e2e-mode)
            with_e2e_mode=true
            ;;
    esac
done

if [[ "$with_e2e_mode" == true ]]; then
    export creatures_backend_dockerfile="$backend_e2e_dockerfile"
    export creatures_migrations_dockerfile="$backend_prod_dockerfile" # Always prod
    export creatures_backend_image="$backend_e2e_image"
    export creatures_backend_migrate_image="$backend_migrations_image" # Always prod
    export creatures_backend_init_job="$backend_e2e_init_job"
    export creatures_backend_init_job_directory="$backend_e2e_init_job_directory"
    export creatures_backend_deployment="$backend_e2e_depolyment"
    export creatures_backend_deployment_name="$backend_e2e_depolyment_name"
    export creatures_backend_service="$backend_e2e_service"
    export creatures_backend_route="$backend_e2e_route"
else
    export creatures_backend_dockerfile="$backend_prod_dockerfile"
    export creatures_migrations_dockerfile="$backend_prod_dockerfile"
    export creatures_backend_image="$backend_prod_image"
    export creatures_backend_migrate_image="$backend_migrations_image"
    export creatures_backend_init_job="$backend_prod_init_job"
    export creatures_backend_init_job_directory="$backend_prod_init_job_directory"
    export creatures_backend_deployment="$backend_prod_depolyment"
    export creatures_backend_deployment_name="$backend_prod_depolyment_name"
    export creatures_backend_service="$backend_prod_service"
    export creatures_backend_route="$backend_prod_route"
fi
