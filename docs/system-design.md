# Arkitektur

## Projektstruktur

Backend organiseres som fire separate C#-projekter i samme .NET solution. Arkitekturen følger en forenklet Clean Architecture, hvor hvert projekt har et tydeligt ansvar, og afhængighederne mellem projekterne begrænses.

Frontend udvikles separat med React og TypeScript og kommunikerer med backend gennem et HTTP-baseret API.

Den planlagte mappestruktur er:

```text
ContractManagement/
├── docs/
│   ├── requirements.md
│   ├── system-design.md
│   └── diagrams/
├── src/
│   ├── ContractManagement.Domain/
│   ├── ContractManagement.Application/
│   ├── ContractManagement.Infrastructure/
│   └── ContractManagement.Api/
├── tests/
│   ├── ContractManagement.Domain.Tests/
│   └── ContractManagement.Application.Tests/
└── ContractManagement.sln
```

Frontend placeres i en separat mappe, når den grundlæggende backendstruktur er etableret.

### Domain
Indeholder systemets centrale entiteter og forretningsregler. Det omfatter blandt andet regler for kontraktdatoer, kontraktstatus og fornyelse af kontrakter.

Domain er uafhængigt af database, API og brugergrænseflade.

### Application
Indeholder systemets use cases og applikationslogik, som koordinerer handlinger såsom oprettelse, redigering, fornyelse og afslutning af kontrakter.

Application afhænger af Domain og kan definere interfaces til funktionalitet, som leveres af eksterne tekniske komponenter.

### Infrastructure
Indeholder de tekniske implementeringer, herunder databasetilgang med Entity Framework Core og SQL Server.

Infrastructure implementerer de nødvendige eksterne funktioner og interfaces, som defineres af de indre lag, og afhænger af disse efter behov.
### Api

Indeholder backendens HTTP-endpoints, håndtering af requests og responses samt konfiguration af dependency injection.

API'et modtager forespørgsler fra frontend, kalder relevante use cases i Application og konfigurerer de tekniske implementeringer fra Infrastructure ved opstart.

### Afhængigheder mellem projekter
Afhængighederne organiseres efter principperne i Clean Architecture:

- **Domain** har ingen afhængigheder til de øvrige projekter.
- **Application** afhænger af Domain.
- **Infrastructure** afhænger af de indre lag, når det er nødvendigt for at implementere deres interfaces og funktionalitet.
- **Api** afhænger af Application og Infrastructure for at håndtere requests og sammensætte applikationen ved opstart.

Afhængighederne skal pege ind mod systemets forretningskerne, så forretningsreglerne ikke bliver bundet til bestemte teknologier.

Formålet er at holde ansvarsområder adskilt og gøre systemet lettere at teste, vedligeholde og udvide.

# Datamodel
## Entiteter
### Supplier
**Attributer:**
- SupplierId (PK)
- Name
- Address
- CVR
- ContactPerson - nullable
- Email - nullable
- PhoneNumber - nullable
- Status

**Formål:**
Repræsenterer en leverandør, som virksomheden har eller har haft kontrakter med. Indeholder leverandørens stamdata, kontaktoplysninger og status. En leverandør kan være knyttet til flere kontrakter, og leverandørens oplysninger og kontrakthistorik bevares, selvom leverandøren markeres som inaktiv.

### Contract
**Attributer:**
- ContractId (PK)
- SupplierId (FK)
- Title
- Description - nullable
- StartDate
- EndDate - nullable
- ActionDate - nullable
- IsActionDateManuallySet
- NoticePeriodValue - nullable
- NoticePeriodUnit - nullable
- ContractStatus
- ActionStatus
- PreviousContractId (FK) - nullable

**Formål:**
Repræsenterer en kontrakt, som virksomheden har indgået med én leverandør. Indeholder kontraktens titel, en eventuel beskrivelse samt start- og slutdato. EndDate er den sidste dag, kontrakten er gældende. ContractStatus beskriver kontraktens livscyklus med værdierne Pending, Active, Completed og Terminated. Statussen Terminated lagres eksplicit og har altid forrang; de effektive statusser Pending, Active og Completed beregnes dynamisk ved læsning ud fra StartDate, EndDate og dags dato. En kontrakt er Active til og med EndDate og bliver Completed dagen efter. En kontrakt uden EndDate forbliver Active, indtil den afbrydes eksplicit og bliver Terminated. Statusberegningen kræver ikke et baggrundsjob.

ActionStatus beskriver status for kontraktens handlingscyklus og har værdierne None, Upcoming, RequiresAction og ActionHandled. Som udgangspunkt beregnes handlingsstatus ud fra ActionDate. En kontrakt uden ActionDate har status None, medmindre en konkret handling, der ikke kræver en handlingsdato, medfører, at kontrakten markeres som ActionHandled. Dette gælder eksempelvis ved eksplicit afbrydelse af kontrakten. ActionDate er en påmindelsesdato, ikke en juridisk opsigelsesdato. Den beregnes som udgangspunkt ud fra EndDate og NoticePeriod, når alle nødvendige oplysninger er tilgængelige; ellers er den automatisk beregnede dato null. En manuelt angivet dato markeres med IsActionDateManuallySet og har forrang for den automatisk beregnede dato. Ændringer i EndDate eller NoticePeriod overskriver ikke en manuelt angivet dato. Når den manuelle dato fjernes, genoptages automatisk beregning. ActionStatus er None uden ActionDate, Upcoming når ActionDate ligger fra dagen efter dags dato til og med 30 dage frem, og RequiresAction fra og med ActionDate. ActionHandled kræver, at en konkret handling eller beslutning og dens udfald er registreret i ContractHistory sammen med medarbejder og tidspunkt. I første version har hver kontrakt én handlingscyklus, og almindelig redigering nulstiller ikke ActionHandled. En fornyelse opretter en selvstændig kontrakt med egen ActionDate og ActionStatus. Hvis kontrakten er oprettet som led i en fornyelse, refererer den til den tidligere kontrakt via PreviousContract.


### ContractLine
**Attributer:**
- ContractLineId (PK)
- ContractId (FK)
- CatalogItemId (FK)
- Producer - nullable
- Model - nullable
- Price
- Quantity - nullable
- Description - nullable
- DeliveryFrequency - nullable
- PaymentFrequency
- InitialAmount - nullable

**Formål:**
Repræsenterer et konkret produkt eller en ydelse, der indgår i en kontrakt. Refererer til en generel produkt- eller ydelseskategori via CatalogItemId og indeholder kontraktspecifikke oplysninger såsom producent, model, beskrivelse, pris, antal og betalingsvilkår. Prisen angiver beløbet pr. enhed pr. betalingsperiode for produkter eller beløbet pr. betalingsperiode for ydelser. En eventuel engangsbetaling ved opstart registreres separat. Samlede priser beregnes af systemet ud fra de registrerede oplysninger og gemmes ikke særskilt.

### CatalogItem
**Attributer:**
- CatalogItemId (PK)
- Name
- Type
- Description - nullable

**Formål:**
Repræsenterer en generel produkt- eller ydelseskategori, der kan knyttes til en ContractLine. Navnet angiver, hvilket produkt eller hvilken ydelse der er tale om, mens typen angiver, om der er tale om et produkt eller en service. En valgfri beskrivelse kan bruges til at uddybe kategorien.

### Employee
**Attributer:**
- EmployeeId (PK)
- Name
- Email

**Formål:**
Repræsenterer en medarbejder i virksomheden. Bruges til at registrere, hvilken medarbejder der har oprettet eller ændret en kontrakt, eller som har håndteret en kontraktrelateret handling. Medarbejderen vælges fra en liste over registrerede medarbejdere.

### ContractHistory
**Attributer:**
- ContractHistoryId (PK)
- ContractId (FK)
- EmployeeId (FK)
- Timestamp
- ActionType
- Description - nullable
- OldValue (JSON) - nullable 
- NewValue (JSON) - nullable

**Formål:**
Registrerer historikken for en kontrakt, herunder oprettelse, væsentlige ændringer og håndtering af kontraktrelaterede handlinger. Hver historikpost knyttes til den relevante kontrakt og registrerer, hvilken medarbejder der udførte handlingen, samt dato og tidspunkt for hændelsen. Ved ændringer gemmes de relevante tidligere og nye værdier i JSON-format, så flere ændringer kan samles i én historikpost. En valgfri beskrivelse giver medarbejderen mulighed for at tilføje yderligere kommentarer. For en handling, der markeres som ActionHandled, skal historikposten beskrive den konkrete handling eller beslutning og dens udfald; registreringen af udfaldet og markeringen som håndteret skal ske samlet. En ren visning eller gennemgang af kontrakten er ikke en sådan handling. En fornyelse registreres som en konkret handling, hvor den nye kontrakt oprettes selvstændigt og refererer til den tidligere kontrakt; en opsigelse registreres med den tilhørende konsekvens for kontraktens status. Historikposter bevares og overskrives ikke.

## Relationer
Supplier (1:N) Contract
Contract (1:N) Contract
Contract (1:N) ContractLine
CatalogItem (1:N) ContractLine 
Employee (1:N) ContractHistory
Contract (1:N) ContractHistory

