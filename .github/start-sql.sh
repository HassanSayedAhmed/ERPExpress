#!/usr/bin/env bash
# Starts an empty SQL Server for one run, with a password that nobody knows, and gives its connection as ERP_SQL.
set -euo pipefail

password="$(openssl rand -hex 16)Aa1!"
echo "::add-mask::$password"
docker run --detach --name sql --publish 1433:1433 --env ACCEPT_EULA=Y --env MSSQL_PID=Express --env MSSQL_SA_PASSWORD="$password" "$SQL_IMAGE" > /dev/null

for _ in $(seq 60); do
  if docker exec --env SQLCMDPASSWORD="$password" sql /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -Q 'select 1' > /dev/null 2>&1; then
    echo "ERP_SQL=Server=localhost;User ID=sa;Password=$password;TrustServerCertificate=true" >> "$GITHUB_ENV"
    exit 0
  fi
  sleep 1
done

docker logs sql
exit 1
