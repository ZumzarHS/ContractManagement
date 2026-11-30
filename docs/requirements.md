# Formål og baggrund
Systemet skal give virksomhed X et samlet overblik over virksomhedens indgåede kontrakter og aftaler med leverandører. Brugerne skal kunne se, hvad de enkelte kontrakter omfatter, herunder tilknyttede produkter eller ydelser og relevante aftaleoplysninger.

Systemet skal gøre det muligt for relevante medarbejdere at administrere kontrakterne og finde de oplysninger, de har brug for. Det skal desuden hjælpe virksomheden med at identificere kontrakter, der nærmer sig udløb eller kræver handling, eksempelvis fornyelse eller opsigelse.

Systemet skal i første omgang anvendes af én virksomhed med flere medarbejdere. Løsningen skal dog designes med henblik på, at den senere kan udvides til flere virksomheder med adskilte data og adgangsrettigheder. Det skal ligeledes være muligt at udvide systemets understøttelse af forskellige kontrakttyper og forretningsbehov uden at skulle ændre hele systemets grundlæggende struktur.

Systemets første version fokuserer på leverandøraftaler, der omfatter produkter eller ydelser med aftalte priser. Håndtering af juridiske processer, elektroniske underskrifter og lignende ligger uden for projektets nuværende scope.

# Målgruppe
Medarbejdere der skal administrere en virksomheds kontrakter, eller medarbejdere med behov for indblik i virksomhedens kontrakter.

# Afgrænsning
Første version fokuserer på overblik og administration af leverandøraftaler. Elektroniske underskrifter og håndtering af juridiske processer er ikke omfattet af projektets nuværende scope.

Login og autentificering er ikke en del af første version. Systemet skal dog understøtte registrering af medarbejderen bag kontraktrelaterede handlinger, så sporbarheden kan implementeres og demonstreres uden et fuldt autentificeringssystem.

# Funktionelle krav
## Leverandører
### FR-001: Opret leverandør
Systemet skal give en bruger mulighed for at oprette en leverandør med dertilhørende oplysninger.

### FR-002: Se leverandører
Systemet skal give en bruger mulighed for at se oplysninger om en registreret leverandør.

### FR-003: Opdatere leverandør
Systemet skal give brugeren mulighed for opdatere oplysninger på en registreret leverandør.

### FR-004: Markere leverandør som inaktiv
Systemet skal give brugeren mulighed for at markere en leverandør som inaktiv uden at slette leverandørens oplysninger eller tilknyttede kontrakthistorik.

### FR-009: Genaktivere leverandør
Systemet skal genaktivere en leverandør så snart der er indgået en ny kontrakt, også selvom kontrakten først træder i kraft senere.

### FR-034: Se leverandørens kontrakter
Systemet skal give brugeren mulighed for at se en leverandørs oplysninger samt en samlet liste over leverandørens aktive og historiske kontrakter.

## Kontrakter
### FR-005: Opret kontrakt
Systemet skal give en bruger mulighed for at oprette en kontrakt med dertilhørende oplysninger.

### FR-006: Se kontrakt
Systemet skal give en bruger mulighed for at se oplysninger om en registreret kontrakt.

### FR-007: Opdatere kontrakt
Systemet skal give brugeren mulighed for opdatere oplysninger på en registreret kontrakt. Systemet skal ikke give brugeren mulighed for at redigere almindelige kontraktoplysninger eller kontraktlinjer på kontrakter med status Completed eller Terminated.

### FR-008: Bevar kontrakthistorik
Systemet skal bevare udløbne kontrakter, så brugeren senere kan tilgå oplysninger om tidligere aftaler.

### FR-032: Forny kontrakt
Systemet skal give brugeren mulighed for at oprette en ny kontrakt på baggrund af en eksisterende kontrakt. Relevante oplysninger fra den eksisterende kontrakt skal kopieres til den nye kontrakt, så brugeren kan genbruge dem ved oprettelsen.

Brugeren skal kunne redigere de kopierede oplysninger, herunder kontraktens datoer, priser, vilkår og kontraktlinjer, inden den nye kontrakt gemmes. Den eksisterende kontrakt skal forblive uændret.

### FR-038: Afbryd kontrakt
Systemet skal give brugeren mulighed for eksplicit at afbryde en kontrakt. Afbrydelsen skal registreres med medarbejder, tidspunkt og en beskrivelse af handlingens udfald. Kontraktens status skal ændres til Afbrudt, og handlingsstatus skal ændres til Håndteret som en del af samme operation. En kontrakt kan afbrydes, uanset om dens StartDate er nået.

### FR-033: Tilgå tidligere kontrakt
Systemet skal give brugeren mulighed for at tilgå den tidligere kontrakt fra en kontrakt, der er oprettet som led i en fornyelse.

## Katalogelementer

### FR-020: Opret katalogelement
Systemet skal give brugeren mulighed for at oprette et katalogelement, der repræsenterer et generelt produkt eller en service.

### FR-021: Se og søge efter katalogelementer
Systemet skal give brugeren mulighed for at se og søge efter eksisterende katalogelementer.

### FR-022: Opret katalogelement fra kontrakt
Systemet skal give brugeren mulighed for at oprette et nyt katalogelement direkte fra kontraktformularen, hvis det ønskede element ikke allerede findes.

## Kontraktlinjer

### FR-023: Tilføj katalogelement til kontrakt
Systemet skal give brugeren mulighed for at tilføje et eksisterende katalogelement til en kontrakt.

### FR-024: Registrer konkrete produktoplysninger
Systemet skal give brugeren mulighed for at registrere producent og model på en kontraktlinje, når det er relevant, samt de øvrige oplysninger, der er nødvendige for at beskrive det aftalte produkt eller den aftalte service.

### FR-026: Tilføj flere kontraktlinjer
Systemet skal give brugeren mulighed for at tilføje flere kontraktlinjer til samme kontrakt, herunder flere linjer med samme katalogelement.

### FR-027: Registrer leveringsfrekvens
Systemet skal give brugeren mulighed for at angive, hvor ofte et produkt skal leveres, eller en service skal udføres, når det er relevant.

### FR-028: Registrer betalingsvilkår
Systemet skal gøre det muligt at registrere en eventuel engangsbetaling samt tilbagevendende betalinger for hver kontraktlinje. Betalinger skal angives med beløb og relevant betalingsfrekvens. For produkter skal systemet som udgangspunkt understøtte en pris pr. enhed og et antal.

### FR-029: Vis prisoplysninger
Systemet skal beregne og vise relevante prisoplysninger for en kontrakt baseret på dens registrerede betalingsvilkår.

Prisoplysningerne skal, når de er relevante og kan beregnes, omfatte:
- Månedlig betaling for løbende betalinger.
- Årlig pris for løbende betalinger.
- Samlet pris for det første kontraktår, inklusive eventuelle engangsbetalinger.
- Samlet pris for hele kontraktperioden, inklusive eventuelle engangsbetalinger.

For kontrakter uden en fast slutdato skal systemet fortsat vise relevante løbende prisoplysninger. Den samlede pris for hele kontraktperioden skal enten udelades eller vises som ikke tilgængelig.

### FR-030: Rediger kontraktlinjer
Systemet skal give brugeren mulighed for at opdatere oplysninger på en eksisterende kontraktlinje.

### FR-031: Fjern kontraktlinjer
Systemet skal give brugeren mulighed for at fjerne en kontraktlinje fra en kontrakt.

## Søgning og filtrering
### FR-010: Søg efter kontrakt
Systemet skal give brugeren mulighed for at søge en kontrakt frem efter kriterier.

### FR-011: Filtrere kontrakter
Systemet skal give brugeren mulighed for at filtrere kontrakter ud fra relevante kriterier, herunder leverandør, handlingsstatus og årlig pris.

### FR-025: Søg kontrakter efter producent
Systemet skal give brugeren mulighed for at finde kontrakter med produkter fra en bestemt producent, når producenten er registreret på de relevante kontraktlinjer.

## Kontraktoverblik og påmindelser
### FR-012: Se samlet kontraktoverblik
Systemet skal give brugeren mulighed for at se en samlet oversigt over virksomhedens kontrakter med relevante oplysninger, herunder handlingsstatus og prisoplysninger.

### FR-013: Identificer kontrakter, der kræver handling
Systemet skal identificere kontrakter, hvor handlingsdatoen er nået eller overskredet, og handlingen ikke er markeret som håndteret. Handlingsstatus omhandler i første version udelukkende handlinger knyttet til handlingsdatoen.

### FR-014: Identificer kontrakter, der snart kræver handling
Systemet skal identificere kontrakter, hvis handlingsdato ligger fra dagen efter dags dato til og med 30 dage frem.

### FR-015: Vis årsag til handlingsstatus
Systemet skal vise, hvorfor en kontrakt kræver handling eller snart kræver handling.

### FR-016: Vis påmindelser i systemet
Systemet skal gøre brugeren opmærksom på relevante kontraktfrister via kontraktoverblikket.

### FR-017: Beregn handlingsdato
Systemet skal automatisk beregne handlingsdatoen ud fra kontraktens EndDate og NoticePeriod, når alle nødvendige oplysninger, herunder opsigelsesvarslets enhed, er tilgængelige. Handlingsdatoen er en påmindelsesdato og ikke en juridisk opsigelsesdato. Hvis EndDate eller oplysninger om NoticePeriod mangler, skal den automatisk beregnede handlingsdato være null.

### FR-018: Rediger handlingsdato manuelt
Systemet skal give brugeren mulighed for manuelt at angive eller ændre en kontrakts handlingsdato samt fjerne den manuelt angivne dato.

### FR-019: Håndter ændringer i kontraktoplysninger
En manuelt angivet handlingsdato skal have prioritet over den automatisk beregnede dato og må ikke overskrives, når kontraktens EndDate eller NoticePeriod ændres. Når den manuelle dato fjernes, skal systemet vende tilbage til automatisk beregning efter FR-017.

### FR-035: Markér handling som håndteret
Systemet skal kun give brugeren mulighed for at markere en handling knyttet til en handlingsdato som håndteret, når medarbejderen har udført en konkret handling eller truffet en konkret beslutning vedrørende kontrakten. Handlingens udfald skal registreres i kontrakthistorikken sammen med medarbejderen og tidspunktet, og registreringen af udfaldet og markeringen som håndteret skal ske samlet. Det er ikke tilstrækkeligt at se eller gennemgå kontrakten eller alene at ændre handlingsstatus. Eksempler på udfald er oprettelse af en fornyet kontrakt med reference til den tidligere kontrakt, opsigelse af kontrakten eller en anden dokumenteret beslutning med tydelig konsekvens for kontrakten. En eksplicit afbrydelse af en kontrakt, jf. FR-038, betragtes altid som en konkret handling og medfører, at kontraktens handlingsstatus ændres til Håndteret kontrakt, også selvom kontrakten ikke har en handlingsdato.

## Sporbarhed og historik

### FR-036: Registrer kontrakthistorik
Systemet skal registrere oprettelse af kontrakter samt væsentlige ændringer og kontraktrelaterede handlinger i en historik. Hver historikpost skal angive medarbejderen, tidspunktet og en beskrivelse af handlingen. For relevante ændringer skal historikken desuden vise de tidligere og nye værdier. Udfaldet af en handling, der markeres som håndteret, skal fremgå af historikken. Tidligere historikposter må ikke overskrives af senere ændringer.

## Medarbejdere
### FR-037: Vælg medarbejder
Systemet skal gøre det muligt at vælge en medarbejder fra en liste over forudregistrerede medarbejdere i forbindelse med kontraktoprettelse, kontraktændringer og håndtering af kontraktrelaterede handlinger.

# Non-funktionelle krav
### NFR-001: Adgang til kontrakter
Alle medarbejdere i virksomheden skal i første version have samme adgang til at se og administrere virksomhedens kontrakter. Rollebaseret adgangskontrol er ikke en del af første version.

### NFR-002: Sporbarhed
Systemet skal kunne identificere den medarbejder, der udfører kontraktrelaterede handlinger, så oprettelser, ændringer og håndtering af handlinger kan knyttes til en bruger og et tidspunkt.

### NFR-003: Platform

Systemets brugergrænseflade skal i første version være målrettet brug på computer. Understøttelse af mobil og tablet er ikke et krav.

# Forretningsregler

### BR-001: Adskil kontraktstatus og handlingsstatus
ContractStatus beskriver kontraktens livscyklus med værdierne Pending, Active, Completed og Terminated. ActionStatus beskriver status for handlingen knyttet til ActionDate med værdierne None, Upcoming, RequiresAction og ActionHandled. De to statusser er uafhængige, og en aktuel handling må ikke automatisk ændre kontraktens livscyklusstatus, bortset fra kontraktstatus Afbrudt, hvor handlingsstatus ændres til Håndteret med tilhørende kontrakthistorik.

### BR-002: Bevar uafklarede handlinger
En kontrakt med en ActionDate, hvor handlingen endnu ikke er håndteret, skal forblive i handlingsoverblikket, indtil den konkrete handling er udført og registreret. En overskredet ActionDate eller kontraktens udløb må ikke automatisk fjerne handlingen fra handlingsoverblikket. Kontrakter uden ActionDate har ingen automatisk planlagt handling og må ikke markeres som ActionHandled alene, fordi de er set eller gennemgået.

### BR-003: Bevar historiske kontraktoplysninger ved fornyelse
Når en kontrakt fornyes, skal den nye kontrakt oprettes som en selvstændig kontrakt. Ændringer i den nye kontrakt må ikke påvirke oplysningerne i den tidligere kontrakt.

### BR-004: Sammenkæd fornyede kontrakter
En kontrakt, der oprettes ved fornyelse, skal referere til den kontrakt, den afløser. Det skal være muligt at navigere mellem kontrakterne i fornyelseskæden.

### BR-005: Håndter fornyelse af kontrakter
Ved fornyelse af en kontrakt med EndDate skal den nye kontrakts StartDate ligge efter den tidligere kontrakts EndDate. Denne regel gælder kun for fornyelse af en eksisterende kontrakt og må ikke forhindre, at uafhængige kontrakter overlapper. En kontrakt uden EndDate skal først afbrydes eksplicit og have status Terminated, før den kan fornyes. En ny kontrakt, der oprettes som fornyelse, skal referere til den tidligere kontrakt via PreviousContract.

### BR-006: Bevar den tidligere kontrakts livscyklus ved fornyelse
Oprettelse af en fornyet kontrakt må ikke i sig selv ændre den tidligere kontrakts status. Den tidligere kontrakt forbliver Active til og med sin EndDate og bliver først Completed dagen efter. En kontrakt uden EndDate forbliver aktiv, indtil den afbrydes eksplicit og bliver Terminated.

### BR-007: Sporbarhed for kontrakthandlinger
Oprettelse af kontrakter, ændringer af eksisterende kontrakter og håndtering af kontraktrelaterede handlinger skal kunne spores til den bruger, der udførte handlingen, og tidspunktet for handlingen. Oprettelse af leverandører og katalogelementer kræver ikke særskilt registrering af, hvem der oprettede dem.

### BR-008: Beregn kontraktens effektive status ud fra livscyklussen
Kontraktens status skal kunne aflæses ved læsning. Status Afbrudt skal lagres og registreres eksplicit og har altid forrang for den dynamiske statusberegning. De effektive statusser Kommende, Aktiv og Afsluttet skal beregnes dynamisk ved læsning ud fra datoerne: Kommende når dags dato er før StartDato, Aktiv fra og med StartDato til og med SlutDato, når SlutDato findes, og Afsluttet når dags dato er efter SlutDato. En kontrakt uden SlutDato forbliver Aktiv fra og med StartDato, indtil den eksplicit afbrydes. Afsluttet og Afbrudt er terminalle statusser. Statusberegningen kræver ikke et baggrundsjob.

### BR-009: Faste priser i kontraktperioden
De registrerede priser og betalingsvilkår for en kontrakt antages at være konstante i kontraktperioden. Systemet skal ikke understøtte automatisk planlagte prisændringer inden for samme kontrakt i første version.

### BR-010: Beregn handlingsstatus ud fra handlingsdatoen
En kontrakt uden handlingsdato har som udgangspunkt handlingsstatus Ingen. Handlingsstatus er Kommende, når handlingsdato ligger fra dagen efter dags dato til og med 30 dage frem. Når dags dato er lig med eller efter handlingsdato, er status Kræver Handling. Efter en konkret handling eller beslutning er registreret som beskrevet i FR-035, er status Håndteret kontrakt. En kontrakt har én handlingscyklus i første version, og almindelig redigering må ikke nulstille at en kontrakt er Håndteret, ligesom en håndteret kontrakt beholder den status den resterende levetid. En fornyelse opretter en ny kontrakt med sin egen Handlingsdato- og status.




