using System.Globalization;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.WpfClient.DTO;


public class KnjigaDTO : OsnovniDTO
{
    public int Id { get; set; }

    private string _isbn = string.Empty;
    public string Isbn
    {
        get => _isbn;
        set => Postavi(ref _isbn, value);
    }

    private string _naziv = string.Empty;
    public string Naziv
    {
        get => _naziv;
        set => Postavi(ref _naziv, value);
    }

    private string _zanr = string.Empty;
    public string Zanr
    {
        get => _zanr;
        set => Postavi(ref _zanr, value);
    }

    
    private string _godinaIzdanja = string.Empty;
    public string GodinaIzdanja
    {
        get => _godinaIzdanja;
        set => Postavi(ref _godinaIzdanja, value);
    }

    private string _cena = string.Empty;
    public string Cena
    {
        get => _cena;
        set => Postavi(ref _cena, value);
    }

    private string _brojStrana = string.Empty;
    public string BrojStrana
    {
        get => _brojStrana;
        set => Postavi(ref _brojStrana, value);
    }

    private List<int> _autoriIds = new List<int>();
    public List<int> AutoriIds
    {
        get => _autoriIds;
        set => Postavi(ref _autoriIds, value);
    }

    private int _izdavacId;
    public int IzdavacId
    {
        get => _izdavacId;
        set => Postavi(ref _izdavacId, value);
    }

    
    public Func<string, bool>? JeIsbnZauzet { get; set; }

    public string AutoriTekst { get; private set; } = string.Empty;

    public KnjigaDTO()
    {
    }

    public KnjigaDTO(Knjiga knjiga)
    {
        Id = knjiga.Id;
        _isbn = knjiga.Isbn;
        _naziv = knjiga.Naziv;
        _zanr = knjiga.Zanr;
        _godinaIzdanja = knjiga.GodinaIzdanja.ToString();
        _cena = knjiga.Cena.ToString("0.00", CultureInfo.InvariantCulture);
        _brojStrana = knjiga.BrojStrana.ToString();
        _autoriIds = new List<int>(knjiga.AutoriIds);
        _izdavacId = knjiga.IzdavacId;
        AutoriTekst = string.Join(", ", knjiga.Autori.Select(a => a.ImePrezime));
    }


    public void PostaviAutore(List<int> autoriIds, string autoriTekst)
    {
        AutoriTekst = autoriTekst;
        AutoriIds = autoriIds;
        OnPropertyChanged(nameof(AutoriTekst));
    }

    public Knjiga ToKnjiga()
    {
        PokusajDecimalni(Cena, out decimal cena);
        return new Knjiga
        {
            Id = Id,
            Isbn = Isbn.Trim(),
            Naziv = Naziv.Trim(),
            Zanr = Zanr.Trim(),
            GodinaIzdanja = int.Parse(GodinaIzdanja.Trim()),
            Cena = cena,
            BrojStrana = int.Parse(BrojStrana.Trim()),
            AutoriIds = new List<int>(AutoriIds),
            IzdavacId = IzdavacId
        };
    }


    protected override string[] ValidiranaSvojstva => new[]
    {
        nameof(Isbn), nameof(Naziv), nameof(Zanr), nameof(GodinaIzdanja), nameof(Cena), nameof(BrojStrana), nameof(AutoriIds)
    };

    protected override string? Validiraj(string svojstvo)
    {
        switch (svojstvo)
        {
            case nameof(Isbn):
                string? greska = ProveriFormat(Isbn, Validacija.IsbnRegex, Validacija.IsbnOpis);
                if (greska == null && JeIsbnZauzet != null && JeIsbnZauzet(Isbn.Trim()))
                {
                    greska = "Knjiga sa tim ISBN-om već postoji.";
                }
                return greska;
            case nameof(Naziv): return ProveriTekst(Naziv);
            case nameof(Zanr): return ProveriTekst(Zanr);
            case nameof(GodinaIzdanja):
                return ProveriCeoBroj(GodinaIzdanja, KnjigaController.MinGodinaIzdanja, DateTime.Today.Year);
            case nameof(Cena):
                if (string.IsNullOrWhiteSpace(Cena))
                {
                    return PorukaObavezno;
                }
                return PokusajDecimalni(Cena, out decimal cena) && cena > 0 ? null : "Unesite cenu veću od nule (npr. 1299.50).";
            case nameof(BrojStrana): return ProveriCeoBroj(BrojStrana, 1, 100000);
            case nameof(AutoriIds):
            case nameof(AutoriTekst):
                return AutoriIds.Count == 0 ? "Dodajte autora knjige." : null;
            default: return null;
        }
    }
}
