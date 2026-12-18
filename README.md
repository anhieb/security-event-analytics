# Security Event Analytics

Projekt im Modul **Web Backends** (HSHL, WS 26/27).

Ein ASP.NET-Core-Backend, das Security-Events (z. B. fehlgeschlagene Logins, Port-Scans) über eine REST-API entgegennimmt, speichert und daraus Incidents erkennt. Das Projekt startet klein und wird schrittweise erweitert.

## Stack

| Bereich | Technik |
|---|---|
| Backend | ASP.NET Core Web API (.NET 10) |
| Datenbank | PostgreSQL (ab Ausbaustufe 2) |
| Container | Docker, Docker Compose |
| CI | GitHub Actions |

Alles kostenfrei, keine Testlizenzen.

## Projektstruktur

```
src/SecurityEventAnalytics.Api/
  Controllers/    REST-Endpunkte
  Models/         Entitäten (Entity, SecurityEvent, Severity)
  Repositories/   Repository-Pattern (aktuell In-Memory)
docker/           Dockerfile und docker-compose
.github/workflows CI-Pipeline
```

## Starten

Lokal (benötigt .NET 10 SDK):

```bash
dotnet run --project src/SecurityEventAnalytics.Api
```

Mit Docker:

```bash
docker compose -f docker/docker-compose.yaml up --build
```

Die API läuft dann unter http://localhost:8080, z. B. `GET /api/securityevents`.

## Ausbaustufen

1. [x] Grundgerüst: Events anlegen und abfragen (In-Memory)
2. [ ] Persistenz mit PostgreSQL (Dapper oder EF Core)
3. [ ] Incident-Erkennung (z. B. 5 fehlgeschlagene Logins in 2 Minuten von einer IP)
4. [ ] Authentifizierung (JWT) und Rollen
5. [ ] Docker-Image per GitHub Actions bauen und veröffentlichen
