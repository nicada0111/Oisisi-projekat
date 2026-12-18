# Informacioni sistem uprave sajma knjiga

Projekat iz predmeta **Osnovi informacionih sistema i softverskog inženjerstva** (2026/2027).

Desktop aplikacija za referenta sajma knjiga, pisana u jeziku C#, po MVC šablonu.

- **Prvi deo** – model podataka, serijalizacija i funkcionalnosti **8.1 – 8.4** kroz konzolnu aplikaciju.
- **Drugi deo (KT2)** – grafički interfejs (WPF) i funkcionalnosti **8.5 – 8.12**: glavni prozor,
  Menu Bar, Toolbar, Status Bar, prikaz entiteta u tabelama, dodavanje, izmena i brisanje
  posetilaca, autora i knjiga, uz **MVC**, **Observer** i **DTO** po uzoru na primer sa vežbi.

## Arhitektura: MVC, Observer i DTO

```
 ConsoleClient (pogled)          WpfClient (pogled)
 ConsoleView/*ConsoleView        View/*.xaml  +  DTO/*DTO (Binding, validacija)
            \                      /
             \                    /         ▲ Update()  (IObserver)
              ▼                  ▼          │
        Core/Controller/*Controller  ── Subscribe(observer)
                     │
              Core/Services (poslovna logika, ValidacijaException)
                     │
              Core/DAO (GenericDAO + Subject)  ──  Core/Observer (IObserver, Subject)
                     │
              Data/*.txt (Serializer)
```

- **Model** – `Core/Models`, DAO i servisi. **Kontroleri** su u `Core/Controller` i koriste ih **oba** pogleda: konzola (`ConsoleView`) i WPF (`View`).
- **Observer** – svaki DAO ima `Subject`. Posle svake izmene `DataContext` ponovo poveže veze između
  entiteta i obavesti posmatrače onih DAO objekata koji su menjani. Glavni prozor i prozor izdavača
  su posmatrači (`IObserver.Update()`) i sami osvežavaju svoje tabele.
- **DTO** – `WpfClient/DTO`: prozori prikazuju i menjaju DTO objekte (`INotifyPropertyChanged`),
  a ne modele. DTO proverava unos (`IDataErrorInfo`), a dugme *Potvrdi* je vezano za `IsValid`.
  Na kraju se DTO pretvara u model (`ToAutor()`, `ToKnjiga()`...) i šalje kontroleru.

## Korišćenje grafičkog interfejsa

| Akcija | Meni | Toolbar | Prečica |
|---|---|---|---|
| Novi entitet (na otvorenom tabu) | File → New | ikonica + | Ctrl+N |
| Izmena označenog entiteta | Edit → Edit | ikonica olovke | Ctrl+E |
| Brisanje označenog entiteta | Edit → Delete | ikonica kante | Ctrl+D |
| Snimanje svih podataka | File → Save | – | Ctrl+S |
| Tab Posetioci / Autori / Knjige | File → Open | – | Ctrl+1 / Ctrl+2 / Ctrl+3 |
| Prozor za izdavače | File → Open → Izdavači | – | Ctrl+I |
| Pretraga (u narednoj fazi, 8.19) | – | polje + lupa | Ctrl+F |
| Zatvaranje aplikacije | File → Close | – | Ctrl+Q |
| O programu | Help → About | – | F1 |

Meniji se otvaraju i preko tastature. Izmena i brisanje su onemogućeni
dok u tabeli nije označen red. U dijalozima se ispod neispravnog polja crvenim slovima ispisuje
greška, a *Potvrdi* je aktivno tek kada su sva polja ispravna.

## Struktura rešenja

```
SajamKnjiga/
├── SajamKnjiga.sln
├── Data/                     tekstualne datoteke sa podacima
├── Core/                     zajednički sloj (koriste ga i konzolna i WPF aplikacija)
│   ├── Controller/           kontroleri (MVC) – jedini ulaz u Core za oba pogleda
│   ├── Observer/             IObserver i Subject
│   ├── Models/               klase entiteta: Posetilac, Autor, Knjiga, Kupovina, Izdavac, Adresa
│   ├── Serialization/        ISerializable + generički Serializer<T>
│   ├── Interfaces/           IEntitet, IDao<T>
│   ├── DAO/                  GenericDAO<T>, DAO klasa za svaki entitet, DataContext
│   ├── Services/             poslovna logika i validacija za svaki entitet
│   └── Utils/                putanje, formati, regularni izrazi, ValidacijaException
├── ConsoleClient/            konzolna aplikacija (CLI)
│   ├── ConsoleView/          glavni meni + prikaz (meni) za svaki entitet
│   ├── Utils/                bezbedan unos (Unos) i tabelarni ispis (TabelaIspis)
│   └── Program.cs
└── WpfClient/                grafička aplikacija (WPF)
    ├── App.xaml(.cs)         pokretanje + zajednički šablon za prikaz grešaka validacije
    ├── Kontroleri.cs         kontroleri iz Core-a nad istim učitanim podacima
    ├── Komande.cs            komande sa prečicama (Ctrl+N, Ctrl+E, ...)
    ├── DTO/                  OsnovniDTO, PosetilacDTO, AutorDTO, KnjigaDTO, IzdavacDTO, KupovinaDTO
    └── View/                 GlavniProzor, dijalozi za posetioca, autora, knjigu i izdavača, IzdavaciProzor
```

Tok poziva: `View (konzola ili WPF) → Controller → Service → DAO → datoteke`,
a nazad: `DAO (Subject) → Update() posmatrača (prozora)`.

## Format datoteka

Jedan red = jedan entitet, vrednosti su razdvojene znakom `|`.
Veze između entiteta čuvaju se preko ID-jeva; liste ID-jeva su razdvojene zarezom.
Datumi su u formatu `dd.MM.yyyy`.

| Datoteka | Format reda |
|---|---|
| `adrese.txt` | `Id\|Ulica\|Broj\|Grad\|Drzava` |
| `autori.txt` | `Id\|Ime\|Prezime\|DatumRodjenja\|AdresaId\|Telefon\|Email\|BrojLicneKarte\|GodineIskustva` |
| `knjige.txt` | `Id\|ISBN\|Naziv\|Zanr\|GodinaIzdanja\|Cena\|BrojStrana\|AutoriIds\|IzdavacId` |
| `posetioci.txt` | `Id\|Ime\|Prezime\|DatumRodjenja\|AdresaId\|Telefon\|Email\|BrojClanskeKarte\|TrenutnaGodinaClanstva\|Status\|ListaZeljaIds` |
| `kupovine.txt` | `Id\|PosetilacId\|KnjigaId\|DatumKupovine\|Ocena\|Komentar` |
| `izdavaci.txt` | `Id\|Sifra\|Naziv\|SefId` |

## Raspodela posla

Raspodela prati oznake iz specifikacije projekta.

### Student1 — `#posetilac`, `#kupovina`, `#izdavac`

- Inicijalna struktura solution-a (`.sln`, projekti `Core` i `ConsoleClient`)
- Konzolni alati: `Unos`, `TabelaIspis`, glavni meni (`ConsoleController`), `Program`
- Modeli i serijalizacija: `Posetilac`, `StatusPosetioca`, `Kupovina`, `Izdavac`
- DAO: `PosetilacDAO`, `KupovinaDAO`, `IzdavacDAO` i njihove veze u `DataContext`
- Servisi: `PosetilacService`, `KupovinaService`, `IzdavacService`
- Konzolni meniji: `PosetilacController`, `KupovinaController`, `IzdavacController`
- Funkcionalnosti 8.1–8.4 za posetioce, kupovine i izdavače

### Student2 — `#autor`, `#knjiga`, `#adresa`

- Serijalizacija (`ISerializable`, `Serializer<T>`), `IEntitet`, `IDao<T>`, `GenericDAO<T>`, `DataPaths`, `Formati`
- `DataContext` (povezivanje entiteta posle učitavanja)
- Modeli i serijalizacija: `Adresa`, `Autor`, `Knjiga`
- DAO: `AdresaDAO`, `AutorDAO`, `KnjigaDAO`
- Servisi: `AdresaService`, `AutorService`, `KnjigaService`, regularni izrazi u `Validacija`
- Konzolni meniji: `AdresaController`, `AutorController`, `KnjigaController`
- Funkcionalnosti 8.1–8.4 za adrese, autore i knjige
- Početni podaci u folderu `Data`

### Drugi deo (8.5 – 8.12)

**Student1** — `#menu_bar`, `#status_bar`, `#prikaz_posetilaca`, `#dodavanje_posetioca`,
`#izmena_posetioca`, `#brisanje_posetioca`, `#dodavanje_knjige`, `#izmena_knjige`

- Konzola: `PosetilacConsoleView`, `KupovinaConsoleView`, `IzdavacConsoleView`, `GlavniMeniConsoleView`
- Core kontroleri: `PosetilacController`, `KupovinaController`, `IzdavacController`
- Status Bar i Menu Bar; `PosetilacDTO`, `KupovinaDTO`, `IzdavacDTO`
- `PosetilacDialog` (tabovi Informacije / Kupljene / Želje), `KnjigaDialog`, `IzdavaciProzor`, `IzdavacDialog`
- Brisanje posetioca

**Student2** — `#glavni_prozor`, `#toolbar`, `#prikaz_autora`, `#dodavanje_autora`,
`#izmena_autora`, `#brisanje_autora`, `#prikaz_knjiga`, `#brisanje_knjige`

- Observer (`IObserver`, `Subject`, obaveštavanje iz DAO sloja)
- Konzola: `AutorConsoleView`, `KnjigaConsoleView`, `AdresaConsoleView`
- Core kontroleri: `AutorController`, `KnjigaController`, `AdresaController`
- WPF projekat, `App`, `Kontroleri`, glavni prozor (posmatrač), Toolbar i `Komande`
- `OsnovniDTO`, `AutorDTO`, `KnjigaDTO`; `AutorDialog`
- Brisanje autora i knjige; README
