# Run PostgreSQL in Docker for local development

Run PostgreSQL 16 in Docker Desktop on Windows. Start the API and Blazor WebAssembly from Visual Studio using their usual HTTPS profiles.

## Start PostgreSQL

Start Docker Desktop. In Git Bash, check that `docker version` reports both `Client` and `Server`, then run:

```bash
docker pull postgres:16

MSYS_NO_PATHCONV=1 docker run -d \
  --name spacecraft-postgres \
  -p 127.0.0.1:5433:5432 \
  -e POSTGRES_DB=spacecraft_maintenance \
  -e POSTGRES_USER=spacecraft \
  -e POSTGRES_PASSWORD=spacecraft_local_dev \
  -v spacecraft-pgdata:/var/lib/postgresql/data \
  postgres:16
```

`5433` is the port on Windows. Docker forwards it to `5432` inside the container. The named volume `spacecraft-pgdata` stores the database files. The password shown here is for this local exercise. `MSYS_NO_PATHCONV=1` keeps Git Bash from rewriting the Linux path in the volume argument.

Wait until PostgreSQL reports `accepting connections`:

```bash
docker exec spacecraft-postgres pg_isready -h 127.0.0.1 -U spacecraft -d spacecraft_maintenance
```

## Connect the API

In Visual Studio, open **Manage User Secrets** for `SpacecraftMaintenanceStation.API`. Save the previous value of `ConnectionStrings:DefaultConnection` so you can switch back. Set the key to the following connection string:

```text
Host=127.0.0.1;Port=5433;Database=spacecraft_maintenance;Username=spacecraft;Password=spacecraft_local_dev
```

Start the API and Blazor. On an empty database, the API applies the EF Core migrations and seeds three maintenance bays. Check `https://localhost:7165/api/bays`, then create a request in a free calendar slot and reload the page.

## Verify the saved request

```bash
docker exec spacecraft-postgres psql -U spacecraft -d spacecraft_maintenance -c 'SELECT * FROM "MaintenanceRequests";'
```

The request should appear in the query output and in the calendar after reload. The double quotes preserve the table name's case in PostgreSQL.

To stop the database and start the same container later:

```bash
docker stop spacecraft-postgres
docker start spacecraft-postgres
```
