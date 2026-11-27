Portfolio API;

Gebruikte technieken

.NET 10

ASP.NET Core Web API

Entity Framework Core

SQL Server

Swagger / Swashbuckle

API-structuur

Ik gebruik Controllers met lagen.

De backend is verdeeld in:

Controllers - verwerken HTTP-requests en responses.

Services - bevatten de applicatielogica en DTO-mapping.

Data - bevat PortfolioDbContext voor de database.

Models - bevatten de database-entiteiten.

DTOs - bepalen welke gegevens de API ontvangt en terugstuurt.

De controllers gebruiken de DbContext niet rechtstreeks. Hiervoor worden services gebruikt.

Functionaliteiten

De API ondersteunt volledige CRUD voor:

Projects

Blogposts

Voor beide zijn de volgende endpoints aanwezig:

GET     /api/Projects
GET     /api/Projects/{id}
POST    /api/Projects
PUT     /api/Projects/{id}
DELETE  /api/Projects/{id}

GET     /api/Blogposts
GET     /api/Blogposts/{id}
POST    /api/Blogposts
PUT     /api/Blogposts/{id}
DELETE  /api/Blogposts/{id}

Database

De applicatie gebruikt SQL Server met Entity Framework Core.

De connection string staat in:

appsettings.json

De database wordt aangemaakt met EF Core migrations:

dotnet ef migrations add InitialCreate
dotnet ef database update

De database heet:

PortfolioDb

De gegevens blijven opgeslagen wanneer de API opnieuw wordt gestart.

Project starten

Ga in de terminal naar de map:

PortfolioApi

Voer daarna uit:

dotnet restore
dotnet run

De terminal toont daarna een adres, bijvoorbeeld:

http://localhost:5132

Het poortnummer kan verschillen.

Swagger

Swagger wordt gebruikt om de API te testen.

Open na het starten van de API:

http://localhost:PORT/swagger

Via Swagger heb ik POST, GET, PUT en DELETE getest voor zowel Projects als Blogposts.

Ook heb ik gecontroleerd dat:

gegevens na een herstart blijven bestaan;

een verwijderd of onbekend id een 404 Not Found teruggeeft.

Database migrations

De eerste migration van dit project heet:

InitialCreate

Hiermee worden de tabellen Projects en Blogposts in SQL Server aangemaakt.

Voor WPFW opdracht 4 heb ik mijn bestaande portfolio API beveiligd en getest.

Ik heb hiervoor ASP.NET Core Identity gebruikt met EF Core. Daarnaast heb ik rollen toegevoegd en een apart xUnit testproject gemaakt.

Wat zit er in het project

De solution bestaat uit twee projecten:

PortfolioApi
PortfolioApi.Tests

PortfolioApi is de gewone API.

PortfolioApi.Tests bevat de tests.

Database

Voor de database gebruik ik SQL Server LocalDB met Entity Framework Core.

De connection string staat in appsettings.json.

Om de database en migrations toe te passen gebruik ik:

cd PortfolioApi
dotnet ef database update

Bij opdracht 4 is ook een Identity migration toegevoegd. Hierdoor zijn tabellen zoals AspNetUsers, AspNetRoles en AspNetUserRoles aangemaakt.

API starten

Ga naar de map van de API:

cd PortfolioApi

Start daarna de API:

dotnet run

Swagger is beschikbaar via:

http://localhost:5132/swagger

Registreren en inloggen

Een nieuwe gebruiker kan registreren via:

POST /api/Auth/register

Iedere nieuwe gebruiker krijgt automatisch de rol Gast.

Inloggen gaat via:

POST /api/Auth/login

Bij een goede login wordt een authentication cookie gebruikt.

Uitloggen gaat via:

POST /api/Auth/logout

Rollen

Ik gebruik drie rollen:

Gast
Editor
Admin

Een Gast kan projecten en blogposts bekijken, maar niet toevoegen, aanpassen of verwijderen.

Een Editor en Admin mogen dit wel.

Voor de beveiligde routes gebruik ik de policy:

CanEdit

Deze policy accepteert de rollen Editor en Admin.

Editor en Admin lokaal instellen

De wachtwoorden van Editor en Admin staan niet in de repository.

Ik gebruik hiervoor .NET User Secrets.

Eerst:

cd PortfolioApi
dotnet user-secrets init

Daarna kunnen lokaal de gegevens worden ingesteld:

dotnet user-secrets set "SeedUsers:EditorEmail" "editor@test.nl"
dotnet user-secrets set "SeedUsers:EditorPassword" "<wachtwoord>"

dotnet user-secrets set "SeedUsers:AdminEmail" "admin@test.nl"
dotnet user-secrets set "SeedUsers:AdminPassword" "<wachtwoord>"

De DbSeeder zorgt ervoor dat de rollen bestaan en dat de lokale Editor en Admin worden aangemaakt.

De wachtwoorden worden dus niet in Git opgeslagen.

Beveiliging van routes

De GET-routes zijn voor iedereen beschikbaar.

De POST-, PUT- en DELETE-routes zijn alleen beschikbaar voor Editor en Admin.

Verwachte resultaten:

Niet ingelogd → 401 Unauthorized
Ingelogd als Gast → 403 Forbidden
Editor → toegestaan
Admin → toegestaan

Routes

Methode

Route

Toegang

GET

/api/Projects

Iedereen

GET

/api/Projects/{id}

Iedereen

POST

/api/Projects

Editor / Admin

PUT

/api/Projects/{id}

Editor / Admin

DELETE

/api/Projects/{id}

Editor / Admin

GET

/api/Blogposts

Iedereen

GET

/api/Blogposts/{id}

Iedereen

POST

/api/Blogposts

Editor / Admin

PUT

/api/Blogposts/{id}

Editor / Admin

DELETE

/api/Blogposts/{id}

Editor / Admin

POST

/api/Auth/register

Iedereen

POST

/api/Auth/login

Iedereen

Testen

Ik heb een apart xUnit testproject gemaakt.

De tests sturen HTTP requests naar de API.

Voor de tests gebruik ik een aparte InMemory database. Hierdoor worden de gegevens uit mijn gewone database niet aangepast.

In de tests gebruik ik steeds:

Arrange
Act
Assert

De tests controleren onder andere:

registratie

login

Gast rol

401 zonder login

403 als Gast

Editor toegang

Admin toegang

Projects CRUD

Blogposts CRUD

Om de tests uit te voeren ga ik naar de hoofdmap van het project:

cd C:\WPFW_Project\Project

Daarna:

dotnet test Project.slnx

Op dit moment zijn alle tests geslaagd:

16 tests
16 geslaagd
0 failed
0 skipped