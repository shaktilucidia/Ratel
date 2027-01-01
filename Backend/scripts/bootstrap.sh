#!/usr/bin/env bash
set -euo pipefail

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
    esac
done

pushd bootstrap
    ./bootstrap.sh "${bootstrap_args[@]}"
popd

pushd deploy
    ./deploy.sh "${deploy_args[@]}"
popd

exit 0
