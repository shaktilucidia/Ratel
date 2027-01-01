#!/usr/bin/env bash
set -euo pipefail

source "$(dirname "$0")/config_env.sh" "ratel-e2e"

./bootstrap.sh --no-monitoring --no-gateway --e2e-mode "ratel-e2e"

source "$(dirname "$0")/variables/setup_variables.sh" --e2e-mode

pushd tests/e2e

    ./run.sh

popd


kind delete cluster --name "$RATEL_CLUSTER"

exit 0
