#!/usr/bin/env bash
set -euo pipefail

RG="${AZURE_RESOURCE_GROUP:?set AZURE_RESOURCE_GROUP}"
APP_ID="{{app}}-{{env}}-app-id"
problems=0

fail() { echo "preflight: $1"; echo "  fix: $2"; problems=$((problems + 1)); }

az group show -n "$RG" -o none 2>/dev/null || fail "resource group $RG is missing" "run infra/bootstrap.sh"

if APP_PRINCIPAL=$(az identity show -g "$RG" -n "$APP_ID" --query principalId -o tsv 2>/dev/null); then
  az role assignment list --assignee "$APP_PRINCIPAL" --scope "$(az group show -n "$RG" --query id -o tsv)" \
    --query "[?roleDefinitionName=='Monitoring Metrics Publisher'] | length(@)" -o tsv | grep -q '^[1-9]' \
    || fail "$APP_ID cannot send telemetry" "run infra/bootstrap.sh (stage Roles)"
else
  fail "identity $APP_ID is missing" "run infra/bootstrap.sh"
fi

grep -q '[{][{]' infra/params/*.bicepparam && fail "a parameter file still has a placeholder" "fill it in infra/params/"

(( problems == 0 )) && echo "preflight: ready" || exit 1
