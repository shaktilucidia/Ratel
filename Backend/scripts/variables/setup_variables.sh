#!/usr/bin/env bash

pushd variables/microservices
    source "$(dirname "$0")/creatures.sh" "$@"
popd

