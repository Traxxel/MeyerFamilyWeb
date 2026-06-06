# Deployment

## Lokaler Start

Alle folgenden Befehle im **Repository-Root** ausfuehren (Ordner mit `XXXYYYZZZ.sln`). API und Web jeweils in einem **eigenen Terminal**.

1. **API von der Kommandozeile:**  
   `dotnet run --project src/XXXYYYZZZ.Api/XXXYYYZZZ.Api.csproj --launch-profile http`  
   erreichbar unter `http://localhost:5002` (Swagger: `/swagger`).

2. **Web (WWW) von der Kommandozeile:**  
   `dotnet run --project src/XXXYYYZZZ.Web/XXXYYYZZZ.Web.csproj --launch-profile http`  
   erreichbar unter `http://localhost:5000`.

3. Migrationen anwenden:
   `dotnet tool run dotnet-ef database update --project src/XXXYYYZZZ.Infrastructure --startup-project src/XXXYYYZZZ.Api --context XXXYYYZZZDbContext`

Das Launch-Profil `http` entspricht den Ports in `Properties/launchSettings.json` (ohne HTTPS).

## Konfiguration

- Development-Konfiguration liegt in den normalen `appsettings*.json`.
- Production-Konfiguration ist vorbereitet in:
  - `src/XXXYYYZZZ.Api/appsettings.Production.json`
  - `src/XXXYYYZZZ.Web/appsettings.Production.json`
- Produktions-Secrets wie Connection Strings und Passwoerter gehoeren in Secret Store, Environment Variables oder den Zielhost, nicht ins Repo.

## Reverse Proxy

- API und Web beruecksichtigen `X-Forwarded-For` und `X-Forwarded-Proto`.
- Hinter Nginx, Apache oder Traefik sollten TLS-Terminierung und Weiterleitung auf die internen ASP.NET-Core-Ports erfolgen.
- `Cors:AllowedOrigins` in der API muss exakt der Origin entsprechen, die der Browser sendet (Schema + Host + Port), z. B. `http://…` bei oeffentlicher HTTP-Seite oder `https://…` wenn TLS am Proxy endet.

## Datenbank

- Fuer Production einen eigenen DB-User mit minimalen Rechten verwenden, z. B. nur auf das `xxxyyyzzz`-Schema.
- Kein Root-Account im laufenden Betrieb.

## Deployment-Ablauf

1. Artefakte bauen.
2. Production-Settings und Secrets setzen.
3. API starten.
4. Migrationen gegen die Ziel-Datenbank ausfuehren.
5. Web-App starten.
6. Login, `GET /api/auth/me` und einen Projekt-CRUD-Smoketest pruefen.
