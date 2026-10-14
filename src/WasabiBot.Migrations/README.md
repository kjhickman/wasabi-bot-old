# WasabiBot.Migrations

Use this project to scaffold and apply EF Core migrations.

## Add a migration

From the repo root:

```bash
dotnet ef migrations add <MigrationName> \
  --project src/WasabiBot.Migrations/WasabiBot.Migrations.csproj \
  --startup-project src/WasabiBot.Migrations/WasabiBot.Migrations.csproj
```

Example:

```bash
dotnet ef migrations add AddInteractionIndexes \
  --project src/WasabiBot.Migrations/WasabiBot.Migrations.csproj \
  --startup-project src/WasabiBot.Migrations/WasabiBot.Migrations.csproj
```

Restore the repository's pinned EF Core CLI tool before running these commands:

```bash
dotnet tool restore --tool-manifest dotnet-tools.json
```

## Apply migrations

Run the migration runner instead of `dotnet ef database update`:

```bash
dotnet run --project src/WasabiBot.Migrations/WasabiBot.Migrations.csproj
```
