# Workshop 2 – Projektstart: repo, tavla och struktur

> **Ni ska inte arbeta i det här repot.** Här finns instruktionen och ett litet exempel, en receptsamling. Ni skapar ett eget repo i steg 1. Titta gärna under **Issues** och **Pull requests** för att se hur kort, gren och kod hänger ihop, men kopiera inte koden till ert projekt.

## Vad ni gör i dag

I workshop 1 arbetade alla i samma repo. Ni skapade en egen gren, mergade den och löste konflikter. I dag sätter ni upp ett eget repo och en tavla från grunden. Vi rekommenderar att ni gör det för ert projekt, så är det klart när ni börjar. Har ni inte kommit så långt går det bra att öva på ett eget repo.

När ni går härifrån har ni:

1. ett repo med en solution som går att klona och starta,
2. en tavla i GitHub Projects med de första user stories,
3. en första skiss på vilka klasser ni behöver.

Del 3, ett helt arbetsvarv med pull requests, är frivillig. Pull requests krävs inte i projektet, men vill ni prova på dem är det ett bra tillfälle.

Kör ni fast skriver ni upp er på kön på tavlan i salen, så kommer läraren.

## Det här behöver ni

- GitHub Desktop och ert GitHub-konto från workshop 1.
- .NET 10 SDK och Visual Studio eller Rider.
- Projektbeskrivningen, och kravspecen om ni har valt projekt. De finns i Canvas.

I instruktionen kallas ni **Person A** och **Person B**. Person A äger repot och tavlan. Ni gör lika mycket arbete, så det spelar ingen roll vem som är vem.

## Så gör ni beroende på var ni är

| Läge | Gör så här |
|------|------------|
| Ni är två och har valt projekt | Följ instruktionen. Repot och tavlan blir de ni använder i projektet. |
| Ni är två men har inte valt projekt | Följ instruktionen. Använd user storyn om receptsamlingen i steg 6 och byt ut den när ni har valt. |
| Du har ingen partner än, eller partnern är inte här | Gör allt själv, både det som står för Person A och för Person B. Hoppa över det som gäller att bjuda in Person B. Säg gärna till läraren om du letar efter en partner. |

Använder ni inte repot i projektet gör ni om del 1 och 2 tillsammans innan ni börjar koda. Det går fort andra gången.

---

## Del 1: Repot

### Steg 1. Skapa repot (Person A)

1. Klicka på **+** uppe till höger på GitHub och välj **New repository**.
2. Ge repot ett namn som passar projektet, eller t.ex. `workshop2` om ni bara övar. Använd inte å, ä, ö eller mellanslag.
3. Välj **Private** eller **Public**. Är repot privat måste ni bjuda in lärarna innan ni lämnar in.
4. Lägg till en **README**.
5. Välj mallen **VisualStudio** under **.gitignore**. Den gör att git hoppar över mapparna `bin` och `obj`, som skapas på nytt varje gång programmet byggs.
6. Skapa repot.
7. Bjud in Person B om ni är två: **Settings → Collaborators → Add people**.

**Person B** tackar ja till inbjudan. Den kommer via e-post och syns under notiserna på GitHub.

### Steg 2. Skapa solutionen (Person A)

1. Klona repot i GitHub Desktop: **File → Clone repository**. Lägg det inte i en mapp som synkas av OneDrive eller iCloud.
2. Skapa ett nytt konsolprojekt för .NET 10 i Visual Studio eller Rider. Välj repots mapp som plats. Finns det ett val för att skapa ett git-repo ska det vara avstängt, för ni har redan ett.
3. Kör programmet och kontrollera att det skriver ut `Hello, World!`.
4. Öppna `.gitignore` i repots mapp och lägg till de här raderna längst ner:
   ```
   .idea/
   .DS_Store
   ```
   Den första gäller Rider och den andra Mac. Lägg till båda även om ni inte använder dem.
5. Titta under **Changes** i GitHub Desktop. Där ska finnas en solution-fil, en `.csproj` och `Program.cs`. Ser ni filer från `bin` eller `obj` ber ni om hjälp **innan** ni committar.
6. Committa till `main` och pusha.

### Steg 3. Hämta och fyll i README (Person B)

1. Klona repot och kör programmet. Startar det på din dator också? Är du ensam klonar du till en ny mapp och provar därifrån. Fortsätt sedan i den första mappen.
2. Öppna `README.md` och skriv vilket projekt det gäller (om ni har valt), vilka ni är och hur man startar programmet. Har ni fått ett gruppnummer skriver ni det också. Är repot publikt och du använder ett alias på GitHub, skriv aliaset.
3. Committa till `main` och pusha.

**Person A** hämtar ändringen med **Fetch origin** och **Pull origin**.

**Kontroll:** öppna fliken **History** i GitHub Desktop. Där ska finnas commits från alla som är med i repot, med rätt namn. Är namnet fel ändrar du det i GitHub Desktop under **Options/Settings → Git**. Använd samma e-post som på ditt GitHub-konto.

---

## Del 2: Tavlan

### Steg 4. Skapa tavlan (Person A)

1. Klicka på din profilbild på GitHub, gå till din profil och öppna fliken **Projects**.
2. Klicka på **New project**, välj **Board** och ge tavlan ett namn.
3. Gå till ert repo, öppna fliken **Projects**, klicka på **Link a project** och välj tavlan.

Tavlan har kolumnerna **Todo**, **In Progress** och **Done**. Det räcker för att komma i gång.

Valde ni en annan mall kan kolumnerna heta **Backlog**, **Ready**, **In progress**, **In review** och **Done**. Det fungerar lika bra. Använd då **Backlog** där det står **Todo** i instruktionen.

### Steg 5. Ge rätt personer tillgång (Person A)

Tavlan har egen behörighet. Att Person B är inbjuden till repot räcker inte.

1. Öppna tavlan, klicka på **…** uppe till höger och välj **Settings → Manage access**.
2. Bjud in **Person B** med rollen **Write**.
3. Är det här tavlan för ert projekt bjuder ni in lärarna med rollen **Read**, eller gör tavlan publik under **Settings**. Lärarna står i inlämningsmappen i Canvas. För en övningstavla behövs det inte.

**Person B** öppnar tavlan och kontrollerar att det går att flytta ett kort när det första kortet finns.

### Steg 6. Lägg in user stories (båda)

Varje user story blir en **issue** i repot. Då får den ett nummer som ni kan hänvisa till från koden.

1. Klicka på **+** längst ner i kolumnen **Todo** och välj **Create new issue**.
2. Välj ert repo.
3. Skriv titeln så här: `US1 – ` och sedan namnet från kravspecen.
4. Klistra in user storyn i beskrivningen och lägg till en rubrik för acceptanskriterierna:
   ```
   (texten från kravspecen)

   ## Acceptanskriterier
   - [ ]
   ```

Lägg in minst **tre** user stories i dag, gärna alla om ni hinner. Är ni två delar ni upp dem. Har ni inte valt projekt lägger ni in receptsamlingens user story här nedanför och hittar på två till.

**Skriv acceptanskriterier för en av dem.** Ett bra kriterium går att testa med ja eller nej. Så här kan det se ut för en receptsamling:

> **User story:** Som användare vill jag kunna lägga till ett recept så att jag hittar det igen.
>
> - [ ] Receptet måste ha ett namn och minst en ingrediens.
> - [ ] Lämnar jag namnet tomt får jag ett meddelande och kan försöka igen.
> - [ ] Receptet finns kvar när jag startar om programmet.

"Det ska vara enkelt att lägga till recept" är inget bra kriterium, eftersom det inte går att kontrollera.

---

## Del 3 (frivillig): Ett helt arbetsvarv

Den här delen är frivillig. Pull requests krävs inte i projektarbetet. Vill ni hoppa över den går ni direkt till del 4.

Nu provar ni hur arbetet går till när ni är två. Ni gör var sin liten ändring samtidigt, på samma rad. Det blir en konflikt med flit, precis som i `Secrets.txt` i workshop 1.

**Är du ensam?** Skapa båda korten och båda grenarna själv. Se till att båda grenarna skapas från `main` innan du mergar någon av dem. Läs igenom och merga dina egna pull requests.

### Steg 7. Ta var sitt kort (båda)

Skapa två issues till på tavlan:

- **Person A:** `Visa välkomsttext`
- **Person B:** `Visa huvudmeny`

Öppna ditt kort, lägg till dig själv under **Assignees** och flytta kortet till **In Progress**. Kom ihåg numret på din issue, t.ex. `#4`.

### Steg 8. Gren, kod och commit (båda, samtidigt)

**Vänta med att merga tills båda har pushat sin gren.**

1. Hämta det senaste till `main` med **Fetch origin** och **Pull origin**.
2. Skapa en gren från `main`: **Current Branch → New Branch**. Döp den efter uppgiften, t.ex. `valkomsttext` eller `huvudmeny`.
3. Byt ut raden `Console.WriteLine("Hello, World!");` i `Program.cs`:
   - **Person A** skriver ut en välkomsttext för ert program.
   - **Person B** skriver ut en enkel meny med två eller tre val.
4. Kör programmet.
5. Committa och klicka på **Publish branch**.

### Steg 9. Pull request (Person A först)

En pull request är en fråga till din partner: "Kan du titta på det här innan det går in i `main`?"

1. **Person A** klickar på **Preview Pull Request** i GitHub Desktop, kontrollerar att **base** är `main` och går vidare med **Create Pull Request**. GitHub öppnas i webbläsaren.
2. Skriv `Closes #4` i beskrivningen, med numret på din egen issue. Skapa pull requesten.
3. **Person B** öppnar den, läser ändringen under **Files changed** och skriver minst en kommentar eller fråga.
4. **Person B** klickar på **Merge pull request**. Välj **Create a merge commit**, inte *Squash and merge*. Squash slår ihop alla commits till en, och då försvinner historiken som visar hur ni har arbetat.
5. Titta på tavlan. Person A:s kort har flyttats till **Done**.

### Steg 10. Lös konflikten (Person B)

Nu har `main` ändrats på samma rad som Person B har ändrat i sin gren.

1. **Person B** byter till `main` i GitHub Desktop och hämtar med **Fetch origin** och **Pull origin**.
2. Byt tillbaka till din gren och välj **Branch → Merge into current branch**. Välj `main`.
3. GitHub Desktop visar en konflikt i `Program.cs`. Öppna filen och lös den **tillsammans**. Ni ska behålla både välkomsttexten och menyn. Ta bort raderna med `<<<<<<<`, `=======` och `>>>>>>>`.
4. Kör programmet. En löst konflikt kan fortfarande innehålla trasig kod.
5. Slutför mergen i GitHub Desktop och pusha.
6. Skapa en pull request på samma sätt som Person A, med numret på din issue. **Person A** läser, kommenterar och mergar.
7. Båda byter till `main`, hämtar och kör programmet. Nu har ni samma kod.

### Så kan ni arbeta i projektet

```
ta ett kort → In Progress → ny gren från main → koda och committa
            → pull request → partnern läser och mergar → Done
```

Att arbeta med grenar och pull requests är frivilligt, inte ett krav. Kraven på tavla, repo och commits står i projektbeskrivningen, avsnitt 8 och 9.

Tre tips:

- **Små grenar.** En gren som lever i två dagar ger få konflikter. En som lever i två veckor ger många.
- **Hämta alltid `main` innan ni skapar en ny gren.**
- **Säg till varandra** innan ni båda ändrar i samma fil.

---

## Del 4: Struktur

### Steg 11. Titta på ett exempel

Så här kan ett konsolprogram för en **receptsamling** delas upp. Delar av det finns som kod i mappen `RecipeApp`:

```
recipe-app/                    ← repot
├── .gitignore
├── README.md
├── docs/                      ← diagram
│   ├── class-diagram.png
│   └── flowchart.png
├── RecipeApp.slnx
└── RecipeApp/                 ← konsolprojektet
    ├── RecipeApp.csproj
    ├── Program.cs
    ├── Menu.cs
    ├── InputReader.cs
    ├── Recipe.cs
    ├── Ingredient.cs
    ├── RecipeBook.cs
    ├── RecipeFile.cs
    └── receptsamling.txt      ← recepten, sparade som text
```

| Klass | Ansvar | Exempel på metoder |
|-------|--------|--------------------|
| `Program` | Startar programmet. Bara några få rader. | `Main` |
| `Menu` | Visar menyer och resultat och anropar rätt metod. | `Run`, `ShowRecipes` |
| `InputReader` | Läser inmatning och frågar igen när något är fel. | `ReadText`, `ReadNumber` |
| `Recipe` | Ett recept: namn, antal portioner och ingredienser. | `AddIngredient`, `ScaleTo` |
| `Ingredient` | En ingrediens: namn, mängd och enhet. | `ToString` |
| `RecipeBook` | Alla recept i en lista, och reglerna för dem. | `Add`, `Remove`, `Search` |
| `RecipeFile` | Sparar recepten till fil och läser in dem igen. | `Save`, `Load` |

Så hänger klasserna ihop:

```
Program → Menu → RecipeBook → Recipe → Ingredient
            ↓         ↓
     InputReader   RecipeFile
```

Lägg märke till:

- **Bara `Menu` och `InputReader` använder `Console`.** De andra klasserna vet inte att det finns en skärm. Det är vad projektbeskrivningen menar med att logiken ligger i egna klasser.
- **`Recipe` och `RecipeBook` är olika saker.** Den ena är *ett* recept, den andra har hand om *alla*.
- **En klass per fil**, och filen heter som klassen.

Det här är ett exempel, inte en mall. Ert projekt behöver andra klasser, och kanske fler eller färre.

### Steg 12. Skissa ert eget

Använd papper eller whiteboard. Skriv ingen kod än.

1. Stryk under substantiven i kravspecen. Har ni inte valt projekt läser ni den kravspec som lockar mest. Vilka av dem är *saker* med egna data? De kan bli klasser. Vilka är bara *egenskaper* hos en sak?
2. Välj två eller tre klasser. Skriv deras ansvar med en mening var. Behöver ni ordet "och" flera gånger gör klassen kanske för mycket.
3. Rita pilar mellan klasserna. Vem behöver känna till vem?
4. Fota skissen. Den är början på ert UML-klassdiagram.

---

## Klart när ni går härifrån

Är du ensam gäller punkterna bara dig.

- [ ] Alla i paret kan pusha till repot, och programmet startar från en ny klon.
- [ ] `bin` och `obj` finns inte i repot på GitHub.
- [ ] Alla har minst en commit med rätt namn.
- [ ] Alla kan flytta kort på tavlan. Är det projektets tavla har lärarna tillgång till den.
- [ ] Minst tre user stories ligger på tavlan, och en av dem har acceptanskriterier.
- [ ] Ni har en skiss med två eller tre klasser.
- [ ] Ni vet vad som återstår innan projektet kan börja: partner, val av projekt eller ett riktigt projektrepo.

## Om ni hinner

- Gör del 3, om ni hoppade över den.
- Lägg in resten av kravspecens user stories.
- Skriv en kommentar på de kort där något är oklart. Det blir underlag när ni ska ta ställning.
- Skapa mappen `docs` och lägg in fotot av skissen.
