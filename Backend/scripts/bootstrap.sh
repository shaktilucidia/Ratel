#!/usr/bin/env bash
set -euo pipefail

cluster="ratel-dev"
bootstrap_args=()
deploy_args=()

for arg in "$@"; do
    case "$arg" in
        --no-monitoring)
            bootstrap_args+=("$arg")
            ;;
        --no-gateway)
            bootstrap_args+=("$arg")
            deploy_args+=("$arg")
            ;;
        --e2e-mode)
            deploy_args+=("$arg")
            ;;
        -*)
            echo "Unknown option: $arg" >&2
            exit 1
            ;;
        *)
            cluster="$arg"
            ;;
    esac
done

source "$(dirname "$0")/config_env.sh" "$cluster"

source "$(dirname "$0")/variables/setup_variables.sh" "$@"

pushd bootstrap
    ./bootstrap.sh "${bootstrap_args[@]}"
popd

pushd deploy
    ./deploy.sh "${deploy_args[@]}"
popd

exit 0
