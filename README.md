# XXXYYYZZZ – Vorlage für eine getrennte Blazor-Web-App und ASP.NET-Core-API

Dieses Repository ist eine **Startvorlage** (Template) für eine kleine, aber vollständige Geschäftsanwendung: **Browser-Frontend** und **REST-API** laufen als **zwei getrennte** ASP.NET-Core-Projekte, teilen sich aber Domänenlogik, Persistenz und DTOs über weitere Bibliotheken.

## 1. Was die Vorlage mitbringt

- **Vertikaler Schnitt**: Anmeldung (Cookie-Auth über die API), Benutzerverwaltung (Admin) und ein **Projekt-CRUD** als durchgängiges Beispiel von der Datenbank bis zur Oberfläche.
- **Klare Schichten**: Domain-Modell, EF-Core-Zugriff, API-Controller und Blazor-UI sind getrennt; gemeinsame Verträge (Requests/Responses) liegen in einem **Shared**-Projekt.
- **MySQL** mit **Pomelo**-Provider, **EF-Core-Migrationen** und vorbereiteten **Production**-Einstellungen (siehe `docs/DEPLOYMENT.md`).
- **Blazor Web** mit **MudBlazor**; die API spricht das Web per **CORS** und **Anmelde-Cookie** an.
- **Tests**: Integrationstests für die API sowie Unit-/Integrationstests für die Infrastruktur (u. a. Auth-Helfer).

## 2. Projektstruktur in der Solution

| Projekt | Rolle |
|--------|--------|
| **XXXYYYZZZ.Domain** | Entitäten, Enums, gemeinsame Basistypen (ohne EF/Web). |
| **XXXYYYZZZ.Shared** | DTOs und API-Verträge für Auth und Projekte. |
| **XXXYYYZZZ.Infrastructure** | EF-Core-`DbContext`, Konfigurationen, Migrationen, Services (Login, Benutzer, Projekte). |
| **XXXYYYZZZ.Api** | ASP.NET-Core-Web-API, Swagger, Authentifizierung, Health-Check. |
| **XXXYYYZZZ.Web** | Blazor-Frontend, ruft die API über einen kleinen Browser-API-Client auf. |

Die Solution-Datei heißt **`XXXYYYZZZ.sln`**. Zwei Testprojekte liegen unter **`tests/`** (API- und Infrastructure-Tests).

> **Hinweis zum Namen:** `XXXYYYZZZ` ist der bewusst generische Projekt- und Namespace-Präfix. Kleinbuchstabige Platzhalter (z. B. Datenbankname `xxxyyyzzz` in Connection Strings) gehören zur gleichen Namensfamilie und sollten bei einer Umbenennung **konsistent** mit ersetzt werden.

## 3. Voraussetzungen

- **.NET SDK** (im Repo per `global.json` auf **10.0.201** mit `rollForward` festgelegt).
- **MySQL** (lokal oder remote), passend zu den Connection Strings in `src/XXXYYYZZZ.Api/appsettings*.json`.
- Optional: **dotnet-ef** als lokales Tool für Migrationen (siehe Befehl in Abschnitt 4).

## 4. Schnellstart (lokal)

1. Repository klonen und im **Repository-Root** öffnen.
2. Datenbank anlegen und Connection String in **`src/XXXYYYZZZ.Api/appsettings.json`** (Development) anpassen.
3. Abhängigkeiten wiederherstellen und bauen, z. B.  
   `dotnet restore` und `dotnet build XXXYYYZZZ.sln`
4. Migrationen anwenden (einmalig oder nach neuen Migrationen):

   ```bash
   dotnet tool run dotnet-ef database update --project src/XXXYYYZZZ.Infrastructure --startup-project src/XXXYYYZZZ.Api --context XXXYYYZZZDbContext
   ```

5. **API** und **Web** in **zwei Terminals** starten (Ports laut `launchSettings`, Profil `http`):

   - API: `dotnet run --project src/XXXYYYZZZ.Api/XXXYYYZZZ.Api.csproj --launch-profile http` → z. B. `http://localhost:5002` (Swagger unter `/swagger`).
   - Web: `dotnet run --project src/XXXYYYZZZ.Web/XXXYYYZZZ.Web.csproj --launch-profile http` → z. B. `http://localhost:5000`.

Unter **Windows** kannst du alternativ **`.\start-api-and-web.ps1`** ausführen; das Skript öffnet zwei PowerShell-Fenster (zuerst API, nach kurzer Pause das Web).

## 5. Produktion und Betrieb

Reverse Proxy, CORS, Secrets und ein empfohlener Deploy-Ablauf sind in **`docs/DEPLOYMENT.md`** beschrieben.

## 6. Tests ausführen

Die Testprojekte sind **nicht** in der Haupt-Solution eingebunden; du kannst sie gezielt bauen und testen, z. B.:

```bash
dotnet test tests/XXXYYYZZZ.Api.Tests/XXXYYYZZZ.Api.Tests.csproj
dotnet test tests/XXXYYYZZZ.Infrastructure.Tests/XXXYYYZZZ.Infrastructure.Tests.csproj
```

## 7. Die Vorlage für ein eigenes Produkt nutzen

- **Namespaces, Projektnamen und Ordner** von `XXXYYYZZZ` auf deinen Markennamen umbenennen; **Datenbank- und Host-Platzhalter** (`xxxyyyzzz` …) ebenfalls anpassen.
- **Cookie-Name**, **DataProtection-ApplicationName** und **CORS-Origins** in API/Web prüfen, sobald andere URLs oder Umgebungen genutzt werden.
- Optional: Solution um die Testprojekte erweitern oder CI so konfigurieren, dass die obigen `dotnet test`-Pfade laufen.

Damit hast du eine **wiederholbare Basis**: gleiche Patterns für neue Entitäten, Endpoints und Blazor-Seiten, ohne Monolith-Frontend und API in einem Prozess.
