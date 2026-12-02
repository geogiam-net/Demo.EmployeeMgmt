:green_book: 
# Technische Aufgabe für Full Stack Developer

## Aufgabenstellung

Die Firma ABC hat eine Web-Anwendung angefordert, mit der ihre Mitarbeiter bestehende Benutzerdaten durchsuchen und bearbeiten können. Die Anwendung soll auch außerhalb des Firmennetzwerkes verwendet werden können.
<br>Die Anwendung muss mit der Datenbank über einen REST-Service kommunizieren, darf also nicht direkt auf die Datenbank zugreifen.

## Aufgabenteil A: Konzeption

Sie nehmen die Rolle eines technischen Beraters ein. 
Wie würden Sie die Anforderungen von Firma ABC ergänzen?
Entwerfen Sie einen Lösungsvorschlag (technisches Konzept/Design) auf Basis der Anforderung des Kunden und unter Berücksichtigung von typischen Best Practices und ihrer persönlichen technischen Expertise.

Berücksichtigen Sie dabei folgende Vorgaben:
<br>Verwenden Sie die bestehende Datenbank (siehe [Ressourcen](#Ressourcen) & [Datenbankschema](#Datenbankschema))

:white_check_mark: **-Mindestanforderung-**

Erstellen Sie eine C# Solution und implementieren Sie die Anwendungen gemäß ihres Lösungsvorschlages und der Anforderungen.
<br>Achten Sie bei der Implementierung auf folgende Punkte und Konzepte:

-	Nutzen Sie die ihnen bekannten Konzepte der objektorientierten Programmierung
-	Dokumentieren Sie Code und Anwendung
-	Achten Sie auf die **Clean Code** Prinzipien
-	Optimieren Sie ihre Lösung damit diese möglichst klein, einfach und effizient ist
-	Nutzen Sie .NET 10 oder neuer
- Implementieren Sie die Webanwendung mit Blazor Interactive Auto Render Mode
-	Gewährleisten Sie, dass die REST-API in einem Linux-basierten Docker Container ausgeführt wird

:eight_spoked_asterisk: **-Optional-**

-	Verwenden Sie [MudBlazor](https://mudblazor.com/)

:warning: **-Einschränkungen-**
-	Die Verwendung eines Object-Relational Mappers (ORM) - bspw. Entity Framework - für den Datenbankzugriff ist nicht erlaubt.
-	Es darf nur der native HttpClient von .NET verwendet werden. Die Verwendung von HttpClient Wrappern - bspw. RestSharp - ist nicht erlaubt.
  
## Aufgabenteil B: Implementierung

Realisieren Sie und dokumentieren Sie den in [Aufgabenteil A](#Aufgabenteil-A-Konzeption)  erarbeiteten Lösungsvorschlag.

## Aufgabenteil C: Technisches Interview

Beim technischen Interview Termin präsentieren Sie Ihr technisches Konzept und Ihre Anwendung.
<br>Anschließend besprechen wir Ihre Implementierung / Ihren Code.

## Ressourcen

Im Ordner [resources](resources) finden Sie ein [MSSQL-Script](resources/database.sql) um eine Datenbank inkl. Datensätzen zu erstellen, außerdem finden Sie eine [docker-compose](resources/docker-compose.yml) Konfiguration um eine SQL-Server Datenbank in Docker zu starten.
<br>Dies ist lediglich eine Hilfestellung, Sie können aber auch eine beliebige andere relationale Datenbank verwenden.

## Datenbankschema

```mermaid
erDiagram
  direction LR
  Benutzer ||--o{ Bankverbindung : hat
  Benutzer {
    uniqueidentifier Id PK
    varchar(50) Anrede
    varchar(50) Vorname
    varchar(50) Nachname
    varchar(50) Strasse
    varchar(6) PLZ
    varchar(50) Stadt
    varchar(50) Benutzer
    varchar(50) Kennwort
    varchar(50) Personalnummer
    varchar(50) EMail
    varchar(50) Geburtsdatum
  }
  Bankverbindung {
    uniqueidentifier Id PK
    uniqueidentifier BenutzerId FK
    varchar(34) IBAN
    varchar(11) BIC
    varchar(50) Bank
  }
```
[BACK TO TOP](#Technische-Aufgabe-für-Full-Stack-Developer)

