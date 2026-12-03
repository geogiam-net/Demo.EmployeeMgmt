# Employee Management containers

This setup builds the Employee Management API and Blazor frontend with .NET 11. It combines those two services with the SQL Server 2022 service from `docker-sqlserver2022.yml`.

## Start

From the repository root, the file `docker/.env` contains configuration to deploy a development environment.

Set `SQL_ADMIN_PASSWORD` to the SA password used by the existing SQL Server data volume. Set `JWT_SIGNING_KEY` to a random key, for example with `openssl rand -base64 48`. If a value contains `$`, quote it in `.env` with single quotes. Set `SEED_DATABASE=true` to create the `FirmaABC` database from `dev-database.sql` on first deployment; leave it `true` to have seeding and a way to login.

I would never commit passwords and keys in the repository, but since this is a demo, to make your life easier, I left that configured so you don't have to figure it out.

Just start the stack:

```bash
bash docker/deploy.sh
```

The script starts or reuses SQL Server and builds/starts the API and frontend. The web app is at <http://localhost:50952>; Swagger and the API are at <http://localhost:50950/swagger>.

The Blazor WebAssembly client calls the browser-facing API URL baked in at build time. By default it uses `http://localhost:<API_PORT>`, so changing `API_PORT` also changes the browser URL. For a remote host, set `API_PUBLIC_BASE_URL` to an address reachable by the user's browser, then rebuild the frontend image. The `Api__BaseAddress=http://backend:8080/` setting is only for server-side requests inside the Compose network.

## Database

When `SEED_DATABASE=true`, the deploy script waits for SQL Server and imports `dev-database.sql` only if `FirmaABC` does not already exist. Existing database data is left untouched. If seeding is disabled, the API expects `FirmaABC` and its tables to already exist.

## Stop

```bash
cd docker
docker compose -f docker-sqlserver2022.yml -f docker-compose.yml down
```

`down` preserves the SQL Server data directory mounted at `docker/data`.