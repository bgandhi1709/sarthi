#!/usr/bin/env bash
set -euo pipefail

RG="${AZURE_RESOURCE_GROUP:?set AZURE_RESOURCE_GROUP}"
BUNDLE="${1:?usage: infra/migrate-sql.sh <path to the EF Core migration bundle>}"
SERVER="{{app}}-{{env}}-sql"
DATABASE="{{app}}"
APP_ID="{{app}}-{{env}}-app-id"

if ! host=$(az sql server show -g "$RG" -n "$SERVER" --query fullyQualifiedDomainName -o tsv 2>/dev/null); then
  echo "SQL server $SERVER does not exist yet; nothing to migrate. The release runs this again after the template."
  exit 0
fi
[[ -n "${GITHUB_ACTIONS:-}" ]] && echo "::add-mask::$host"
if ! az sql db show -g "$RG" -s "$SERVER" -n "$DATABASE" -o none 2>/dev/null; then
  echo "Database $DATABASE does not exist yet; nothing to migrate."
  exit 0
fi

ip=$(curl --silent --fail https://api.ipify.org)
rule="migrate-${GITHUB_RUN_ID:-local}"
az sql server firewall-rule create -g "$RG" -s "$SERVER" -n "$rule" --start-ip-address "$ip" --end-ip-address "$ip" -o none
trap 'az sql server firewall-rule delete -g "$RG" -s "$SERVER" -n "$rule" -o none' EXIT

sql() { sqlcmd -S "tcp:$host,1433" -d "$DATABASE" --authentication-method ActiveDirectoryDefault -b -l 60 -Q "$1"; }

for attempt in 1 2 3 4 5 6; do
  sql "SELECT 1" >/dev/null 2>&1 && break
  (( attempt == 6 )) && { echo "the database did not wake up in time"; exit 1; }
  echo "waiting for the database to wake up ($attempt/6)"
  sleep 20
done

"$BUNDLE" --connection "Server=tcp:$host,1433;Database=$DATABASE;Authentication=Active Directory Default;Encrypt=True;Connection Timeout=60"

sql "IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'$APP_ID') CREATE USER [$APP_ID] FROM EXTERNAL PROVIDER;
ALTER ROLE db_datareader ADD MEMBER [$APP_ID];
ALTER ROLE db_datawriter ADD MEMBER [$APP_ID];"
echo "migrated, and $APP_ID can read and write"
