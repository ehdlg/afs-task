set -euo pipefail

/opt/mssql/bin/sqlservr &

echo "Waiting for SQL Server to start..."
for i in {1..60}; do
  /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "${SA_PASSWORD}" -C -Q "SELECT 1" >/dev/null 2>&1 && break || true
  sleep 2
done

echo "Creating database [afs] if not exists..."
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "${SA_PASSWORD}" -C -Q "IF DB_ID('afs') IS NULL CREATE DATABASE [afs];"

wait -n

