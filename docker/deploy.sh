#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")"

if [[ ! -f .env ]]; then
  echo "Missing docker/.env. Copy docker/.env.example to docker/.env and set the required values." >&2
  exit 1
fi

set -a
source .env
set +a

: "${SQL_ADMIN_PASSWORD:?Set SQL_ADMIN_PASSWORD in docker/.env}"
: "${JWT_SIGNING_KEY:?Set JWT_SIGNING_KEY in docker/.env}"
SQL_DATABASE="${SQL_DATABASE:-FirmaABC}"
SEED_DATABASE="${SEED_DATABASE:-false}"

case "${SEED_DATABASE,,}" in
  true|false) ;;
  *) echo "SEED_DATABASE must be true or false." >&2; exit 1 ;;
esac

compose=(docker compose -f docker-sqlserver2022.yml -f docker-compose.yml)
"${compose[@]}" up -d sql-server

if [[ "${SEED_DATABASE,,}" == "true" ]]; then
  if [[ "$SQL_DATABASE" != "FirmaABC" ]]; then
    echo "SEED_DATABASE=true requires SQL_DATABASE=FirmaABC because docker/dev-database.sql creates that database." >&2
    exit 1
  fi

  sqlcmd_in_server() {
    "${compose[@]}" exec -T sql-server /bin/sh -c '
      tool=/opt/mssql-tools18/bin/sqlcmd
      [ -x "$tool" ] || tool=/opt/mssql-tools/bin/sqlcmd
      exec "$tool" -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C "$@"
    ' sh "$@"
  }

  echo "Waiting for SQL Server to accept connections..."
  ready=false
  for _ in {1..60}; do
    if sqlcmd_in_server -b -Q "SELECT 1" >/dev/null 2>&1; then
      ready=true
      break
    fi
    sleep 2
  done

  if [[ "$ready" != "true" ]]; then
    echo "SQL Server did not become ready in time." >&2
    exit 1
  fi

  database_exists="$(sqlcmd_in_server -h -1 -W -b -Q "SET NOCOUNT ON; SELECT CASE WHEN DB_ID(N'FirmaABC') IS NULL THEN 0 ELSE 1 END;" | tr -d '[:space:]')"
  if [[ "$database_exists" == "0" ]]; then
    echo "Creating FirmaABC with the development schema and sample data..."
    sqlcmd_in_server -b -i /docker-init/dev-database.sql
  else
    echo "FirmaABC already exists; leaving its data unchanged."
  fi
fi

"${compose[@]}" up --build -d backend frontend