## Projektstatus

- [x] Grundstruktur erstellt und auf .NET 10 aktualisiert
- [x] Paket 1 abgeschlossen
- [x] Paket 2 abgeschlossen
- [x] Paket 3 abgeschlossen
- [x] Paket 4 abgeschlossen
- [x] Paket 5 abgeschlossen
- [x] Paket 6 abgeschlossen
- [x] Paket 7 abgeschlossen
- [x] Paket 8 abgeschlossen
- [x] Paket 9 abgeschlossen
- [x] Paket 10 abgeschlossen
- [x] Paket 11 abgeschlossen
- [x] Paket 12 abgeschlossen
- [x] Paket 13 abgeschlossen
- [x] Paket 14 abgeschlossen
- [x] Paket 15 abgeschlossen
- [x] Paket 16 abgeschlossen

---

# Architektur- und Umsetzungsplan: Blazor + MudBlazor + API + MySQL mit .NET 10

## 1. Tech-Stack

Für Dein Ziel wird folgender Stack verwendet:

- **Frontend:** Blazor Web App mit interaktiven Komponenten
- **UI-Komponenten:** MudBlazor
- **Backend/API:** ASP.NET Core Web API
- **Sprache:** C#
- **Framework:** .NET 10
- **Datenbank:** MySQL
- **ORM:** Entity Framework Core mit MySQL Provider
- **Authentifizierung:** Cookie-basierte Anmeldung
- **Autorisierung:** Rollenbasiert
- **Passwortspeicherung:** nur als Hash, niemals im Klartext
- **Deployment später möglich auf:** Linux, Windows, Docker, Reverse Proxy

## 2. Zielarchitektur

Die Anwendung besteht aus drei Schichten:

1. **Blazor-Frontend**
   - Login
   - geschützte Seiten
   - Formulare, Tabellen, Dialoge
   - Aufruf der API

2. **Web API**
   - validiert Anfragen
   - prüft Anmeldung und Rollen
   - kapselt Geschäftslogik
   - greift auf die Datenbank zu

3. **MySQL-Datenbank**
   - Benutzer
   - Rollen
   - Fachtabellen
   - Protokoll- und Konfigurationstabellen

Wichtig:  
Das Frontend greift **nicht direkt** auf MySQL zu.  
Der Zugriff läuft immer über die API.

---

## 3. Login-Konzept

Empfohlen ist ein klassisches Login mit E-Mail oder Benutzername und Passwort.

### Ablauf

1. Benutzer öffnet Login-Seite
2. Login-Daten werden an die API gesendet
3. API prüft Benutzer und Passwort-Hash
4. Bei Erfolg erstellt die API eine authentifizierte Sitzung
5. Das Frontend zeigt nur noch erlaubte Seiten und Funktionen

### Warum dieses Modell

- einfach verständlich
- gut testbar
- gut per Vibe Coding umsetzbar
- später leicht um 2FA, Passwort-Reset oder externe Logins erweiterbar

---

## 4. Rollenmodell

Starte einfach und klar:

- **Admin**
  - Benutzer verwalten
  - Rollen vergeben
  - Systemeinstellungen pflegen

- **Manager**
  - fachliche Daten verwalten
  - Berichte sehen
  - keine Benutzerverwaltung

- **User**
  - eigene Daten sehen und bearbeiten
  - normale Fachfunktionen

### Empfehlung

Speichere Benutzer und Rollen getrennt:

- `Users`
- `Roles`
- `UserRoles`

Damit bleibt das Modell flexibel.

---

## 5. Projektstruktur

Empfohlen ist eine Solution mit mehreren Projekten:

```text
MyApp.sln
/src
  MyApp.Web          -> Blazor Frontend
  MyApp.Api          -> ASP.NET Core Web API
  MyApp.Domain       -> Entitäten, Enums, Interfaces
  MyApp.Infrastructure -> EF Core, MySQL, Repositories, Auth-Implementierung
  MyApp.Shared       -> DTOs, Requests, Responses, Validierungsmodelle
/tests
  MyApp.Api.Tests
  MyApp.Web.Tests
```

### Zweck der Projekte

- **MyApp.Web**
  - Seiten
  - Komponenten
  - Layout
  - Auth-State im Frontend
  - API-Clients

- **MyApp.Api**
  - Controller oder Minimal APIs
  - Authentifizierung
  - Autorisierung
  - Business-Endpunkte

- **MyApp.Domain**
  - Kernmodelle
  - Regeln
  - Rollen- und Status-Definitionen

- **MyApp.Infrastructure**
  - Datenbankkontext
  - EF Core Mappings
  - Datenzugriff
  - Passwort-Hashing
  - technische Services

- **MyApp.Shared**
  - gemeinsame Modelle zwischen Web und API

---

# Umsetzungs-Pakete für Vibe Coding

Die Pakete sind absichtlich klein geschnitten, damit Du sie nacheinander bauen, testen und stabilisieren kannst.

## Paket 1: Solution und Grundstruktur aufsetzen

**Status:** Erledigt

### Ziel

Die technische Basis anlegen.

### Inhalt

- neue .NET-10-Solution erstellen
- Projekte `Web`, `Api`, `Domain`, `Infrastructure`, `Shared` anlegen
- Projektverweise sauber setzen
- gemeinsame Build-Struktur festlegen
- `appsettings` und Umgebungen vorbereiten

### Ergebnis

Eine sauber kompilierende Grundlösung ohne Fachlogik.

### Done-Kriterien

- [x] Solution baut fehlerfrei
- [x] alle Projekte referenzieren korrekt
- [x] Startprojekte sind definiert

---

## Paket 2: MudBlazor im Frontend integrieren

**Status:** Erledigt

### Ziel

Das Designsystem und die Komponentenbasis einbauen.

### Inhalt

- MudBlazor installieren
- Theme definieren
- Grundlayout mit Navigation, Header und Content-Bereich anlegen
- Fehlerseite, Ladezustände und leere Zustände vorbereiten

### Ergebnis

Das Frontend hat ein modernes Grundlayout.

### Done-Kriterien

- [x] Startseite rendert sauber
- [x] Navigation funktioniert
- [x] MudBlazor-Komponenten sind einsatzbereit

---

## Paket 3: Domain-Modelle definieren

**Status:** Erledigt

### Ziel

Die fachlichen und technischen Kernmodelle definieren.

### Inhalt

- `User`
- `Role`
- `UserRole`
- Basisklassen für Auditing, z. B. `CreatedAt`, `ModifiedAt`
- Enums für Statuswerte
- saubere Namenskonventionen festlegen

### Ergebnis

Ein stabiles Modell für Auth und spätere Fachobjekte.

### Done-Kriterien

- [x] Entitäten sind eindeutig
- [x] Beziehungen sind klar
- [x] keine UI- oder DB-spezifische Logik im Domain-Projekt

---

## Paket 4: Datenbankzugriff mit EF Core und MySQL

**Status:** Erledigt

### Ziel

Persistenzschicht aufbauen.

### Inhalt

- EF Core einrichten
- MySQL Provider anbinden
- `DbContext` erstellen
- Entity-Mappings konfigurieren
- erste Migration anlegen
- Datenbankverbindung über Konfiguration herstellen
- MySQL-Root-Passwort lautet Test123

### Ergebnis

Die Anwendung kann auf MySQL zugreifen.

### Done-Kriterien

- [x] Migration ist erzeugt
- [x] Tabellen wurden lokal erfolgreich angewendet
- [x] Verbindung zur DB funktioniert lokal

---

## Paket 5: Benutzer- und Rollenmodell in der DB

**Status:** Erledigt

### Ziel

Login und Rollen technisch persistierbar machen.

### Inhalt

- Tabellen für Benutzer und Rollen erstellen
- Seed-Daten für initiale Rollen
- ersten Admin-Benutzer anlegen: Username stefan@meyer-luenen.de Passwort Test123!
- Unique Constraints für Benutzername und E-Mail
- Aktiv/Inaktiv-Status ergänzen

### Ergebnis

Die Datenbasis für Anmeldung und Berechtigungen steht.

### Done-Kriterien

- [x] Admin-Benutzer existiert
- [x] Rollen sind in der DB vorhanden
- [x] Benutzer-Rollen-Zuordnung funktioniert

---

## Paket 6: Passwort-Hashing und Auth-Service

**Status:** Erledigt

### Ziel

Sichere Anmeldung implementieren.

### Inhalt

- Passwort nie im Klartext speichern
- Hashing-Service implementieren
- Passwortprüfung kapseln
- Login-Service erstellen
- Fehlerfälle sauber behandeln

### Ergebnis

Es gibt eine technische Grundlage für sicheres Login.

### Done-Kriterien

- [x] Passwort wird gehasht gespeichert
- [x] Passwortprüfung funktioniert
- [x] ungültige Logins werden korrekt abgewiesen

---

## Paket 7: API-Grundgerüst und Auth-Endpunkte
**Status:** Erledigt


### Ziel

Die API bereitstellen, über die das Frontend arbeitet.

### Inhalt

- API-Projekt konfigurieren
- Standard-Middleware einrichten
- Endpunkte für Login, Logout und Session-Status
- DTOs für Requests und Responses
- einheitliches Fehlerformat definieren

### Ergebnis

Das Frontend kann sich über die API anmelden.

### Done-Kriterien

- [x] `POST /api/auth/login` funktioniert
- [x] `POST /api/auth/logout` funktioniert
- [x] `GET /api/auth/me` liefert den aktuellen Benutzer

---

## Paket 8: Cookie-Authentifizierung und Rollenprüfung

**Status:** Erledigt

### Ziel

Geschützte Bereiche technisch absichern.

### Inhalt

- Cookie Authentication konfigurieren
- Claims aufbauen
- Rollen aus DB in Claims übernehmen
- `[Authorize]` und Rollenregeln verwenden
- Session-Lebensdauer definieren

### Ergebnis

Nur berechtigte Benutzer sehen geschützte Funktionen.

### Done-Kriterien

- [x] nicht eingeloggte Nutzer werden blockiert
- [x] Admin-Seiten sind nur für Admins erreichbar
- [x] Rollenprüfung funktioniert stabil

---

## Paket 9: Login-Seite im Blazor-Frontend

**Status:** Erledigt

### Ziel

Die Anmeldung im UI nutzbar machen.

### Inhalt

- Login-Form mit MudBlazor
- Validierung
- API-Aufruf an Login-Endpunkt
- Fehleranzeige
- Weiterleitung nach erfolgreichem Login

### Ergebnis

Benutzer können sich über die Oberfläche anmelden.

### Done-Kriterien

- [x] Login mit gültigen Daten funktioniert
- [x] Fehler werden verständlich angezeigt
- [x] nach Login wird korrekt navigiert

---

## Paket 10: Geschützte Layouts, Navigation und Rechte im UI

**Status:** Erledigt

### Ziel

Das Frontend an Benutzerstatus und Rollen anpassen.

### Inhalt

- geschützte Seiten
- Login-Redirect
- Navigation je nach Rolle einblenden
- Komponenten für `Authorized` und `NotAuthorized`
- aktuelle Benutzerinfos anzeigen

### Ergebnis

Das UI reagiert sichtbar auf Berechtigungen.

### Done-Kriterien

- [x] Menüpunkte sind rollengesteuert
- [x] geschützte Seiten sind nicht anonym erreichbar
- [x] Benutzerstatus ist im UI sichtbar

---

## Paket 11: Benutzerverwaltung für Admins

**Status:** Erledigt

### Ziel

Ein Admin kann Benutzer und Rollen verwalten.

### Inhalt

- Benutzerliste
- Benutzer anlegen
- Benutzer bearbeiten
- Passwort zurücksetzen
- Rollen zuweisen
- Aktiv/Inaktiv schalten

### Ergebnis

Die Administration ist ohne DB-Zugriff möglich.

### Done-Kriterien

- [x] Admin kann Benutzer pflegen
- [x] Rollenänderungen wirken sofort oder nach Neuanmeldung
- [x] Formulare sind validiert

---

## Paket 12: Basis für Fachmodule / CRUD-Muster

**Status:** Erledigt

### Ziel

Ein wiederverwendbares Muster für echte Geschäftsdaten schaffen.

### Inhalt

- erstes Fachobjekt als Beispiel anlegen, z. B. `Projekt`, `Kunde` oder `Auftrag`
- Listenansicht
- Detailansicht
- Erstellen/Bearbeiten/Löschen
- API-Endpunkte und DTOs
- Filter, Paging, Sortierung

### Ergebnis

Ein Blaupause-Modul für weitere Fachbereiche.

### Done-Kriterien

- [x] kompletter CRUD-Flow funktioniert
- [x] API und UI sind sauber getrennt
- [x] Muster ist für weitere Module kopierbar

---

## Paket 13: Validierung, Fehlerbehandlung und Logging

**Status:** Erledigt

### Ziel

Die Anwendung robuster machen.

### Inhalt

- serverseitige Validierung
- clientseitige Formularvalidierung
- globales Error Handling
- strukturiertes Logging
- technische und fachliche Fehlermeldungen trennen

### Ergebnis

Fehler sind nachvollziehbar und beherrschbar.

### Done-Kriterien

- [x] Fehler werden geloggt
- [x] Benutzer sieht verständliche Meldungen
- [x] API liefert konsistente Fehlerantworten

---

## Paket 14: Sicherheitshärtung

**Status:** Erledigt

### Ziel

Die App produktionsnäher machen.

### Inhalt

- sichere Passwortregeln
- CSRF-Schutz passend zum Auth-Modell
- Rate Limiting für Login
- sichere Cookie-Optionen
- Eingabevalidierung und Schutz vor Overposting
- minimale Rechte für DB-User

### Ergebnis

Die Anwendung ist deutlich sicherer.

### Done-Kriterien

- [x] Sicherheitsregeln dokumentiert
- [x] Login-Endpunkte sind gehärtet
- [x] DB-Zugriff nutzt keinen unnötig privilegierten Account

---

## Paket 15: Tests und Qualitätssicherung

**Status:** Erledigt

### Ziel

Änderungen stabil halten.

### Inhalt

- Unit Tests für Auth-Logik
- Integrationstests für API-Endpunkte
- Tests für Rollenprüfung
- Testdaten und Testkonfiguration
- Smoke-Tests für wichtige UI-Flows

### Ergebnis

Die Kernfunktionen sind abgesichert.

### Done-Kriterien

- [x] Login-Test vorhanden
- [x] Rollen-Test vorhanden
- [x] mindestens die kritischen API-Wege sind getestet

---

## Paket 16: Deployment und Betriebsfähigkeit

**Status:** Erledigt

### Ziel

Die Anwendung lokal, auf Testsystemen und später produktiv betreiben können.

### Inhalt

- Konfiguration für Development und Production
- Connection Strings und Secrets trennen
- Reverse Proxy berücksichtigen
- Docker optional vorbereiten
- Datenbankmigrationen für Deployment-Flow definieren

### Ergebnis

Die App ist bereit für Test- und Produktivbetrieb.

### Done-Kriterien

- [x] Start in Zielumgebung dokumentiert
- [x] Konfiguration ist trennbar je Umgebung
- [x] Deployment-Ablauf ist reproduzierbar

---

# Empfohlene Reihenfolge

1. Grundstruktur
2. UI-Basis
3. Domain
4. DB-Zugriff
5. Benutzer und Rollen
6. Passwort-Hashing
7. API-Auth-Endpunkte
8. Cookie-Auth und Rollenprüfung
9. Login-UI
10. geschützte Navigation
11. Admin-Benutzerverwaltung
12. erstes Fachmodul
13. Validierung und Logging
14. Sicherheitshärtung
15. Tests
16. Deployment

---

# Vibe-Coding-Hinweise

## Kleine Prompts statt Riesenvorgaben

Arbeite pro Paket mit einem klaren Einzelziel, z. B.:

- „Erzeuge die EF-Core-Entitäten für User, Role und UserRole.“
- „Baue eine Login-Seite mit MudBlazor und Validation.“
- „Erstelle einen API-Endpunkt für Login mit Cookie-Authentifizierung.“

## Immer erst lauffähig, dann schön

Erst:

- kompilierbar
- testbar
- minimal funktionsfähig

Danach:

- Refactoring
- Namensverbesserung
- Aufräumen
- Styling

## Shared-Verträge früh stabil halten

DTOs und Response-Modelle nicht in jedem Paket neu erfinden.  
Lieber früh sauber schneiden, damit Web und API stabil gekoppelt bleiben.

## Sicherheitslogik nie im UI verstecken

Das UI darf Dinge ausblenden.  
Die eigentliche Prüfung muss immer in der API passieren.

---

# Nächster sinnvoller Start

Beginne mit **Paket 1 bis 3** in einem Zug.  
Danach **Paket 4 bis 8**, damit Anmeldung und Rollen technisch stehen.  
Erst dann lohnt sich der Ausbau der eigentlichen Fachmodule.



