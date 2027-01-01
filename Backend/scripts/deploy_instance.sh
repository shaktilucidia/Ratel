#!/usr/bin/env bash
set -euo pipefail

source "$(dirname "$0")/config_env.sh" "ratel-dev"
source "$(dirname "$0")/variables/setup_variables.sh"

./bootstrap.sh "ratel-dev"

exit 0
