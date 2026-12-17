using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;
namespace SajamKnjiga.WpfClient.DTO;

public class AutorDTO : OsnovniDTO
{
    public int Id { get; set; }
    public int AdresaId { get; set; }

    private string _ime = string.Empty;
    public string Ime
    {
        get => _ime;
        set => Postavi(ref _ime, value);
    }

    private string _prezime = string.Empty;
    public string Prezime
    {
        get => _prezime;
        set => Postavi(ref _prezime, value);
    }
    private DateTime? _datumRodjenja;
    public DateTime? DatumRodjenja
    {
        get => _datumRodjenja;
        set => Postavi(ref _datumRodjenja, value);
    }
    private string _telefon = string.Empty;
    public string Telefon
    {
        get => _telefon;
        set => Postavi(ref _telefon, value);
    }
    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => Postavi(ref _email, value);
    }

    private string _brojLicneKarte = string.Empty;
    public string BrojLicneKarte
    {
        get => _brojLicneKarte;
        set => Postavi(ref _brojLicneKarte, value);
    }

    private string _godineIskustva = string.Empty;
    public string GodineIskustva
    {
        get => _godineIskustva;
        set => Postavi(ref _godineIskustva, value);
    }

    private string _ulica = string.Empty;
    public string Ulica
    {
        get => _ulica;
        set => Postavi(ref _ulica, value);
    }
    private string _broj = string.Empty;
    public string Broj
    {
        get => _broj;
        set => Postavi(ref _broj, value);
    }
    private string _grad = string.Empty;
    public string Grad
    {
        get => _grad;
        set => Postavi(ref _grad, value);
    }

    private string _drzava = string.Empty;
    public string Drzava
    {
        get => _drzava;
        set => Postavi(ref _drzava, value);
    }
    public Func<string, bool>? JeBrojLicneKarteZauzet { get; set; }

    public string ImePrezime => $"{Ime} {Prezime}";
    public AutorDTO()
    {
    }
    public AutorDTO(Autor autor)
    {
        Id = autor.Id;
        AdresaId = autor.AdresaId;
        _ime = autor.Ime;
        _prezime = autor.Prezime;
        _datumRodjenja = autor.DatumRodjenja;
        _telefon = autor.Telefon;
        _email = autor.Email;
        _brojLicneKarte = autor.BrojLicneKarte;
        _godineIskustva = autor.GodineIskustva.ToString();
        if (autor.Adresa != null)
        {
            _ulica = autor.Adresa.Ulica;
            _broj = autor.Adresa.Broj;
            _grad = autor.Adresa.Grad;
            _drzava = autor.Adresa.Drzava;
        }
    }

    public Autor ToAutor()
    {
        return new Autor
        {
            Id = Id,
            AdresaId = AdresaId,
            Ime = Ime.Trim(),
            Prezime = Prezime.Trim(),
            DatumRodjenja = DatumRodjenja ?? DateTime.Today,
            Telefon = Telefon.Trim(),
            Email = Email.Trim(),
            BrojLicneKarte = BrojLicneKarte.Trim(),
            GodineIskustva = int.Parse(GodineIskustva.Trim())
        };
    }

    public Adresa ToAdresa()
    {
        return new Adresa
        {
            Id = AdresaId,
            Ulica = Ulica.Trim(),
            Broj = Broj.Trim(),
            Grad = Grad.Trim(),
            Drzava = Drzava.Trim()
        };
    }

    protected override string[] ValidiranaSvojstva => new[]
    {
        nameof(Ime), nameof(Prezime), nameof(DatumRodjenja), nameof(Telefon), nameof(Email),
        nameof(BrojLicneKarte), nameof(GodineIskustva), nameof(Ulica), nameof(Broj), nameof(Grad), nameof(Drzava)
    };

    protected override string? Validiraj(string svojstvo)
    {
        switch (svojstvo)
        {
            case nameof(Ime): return ProveriTekst(Ime);
            case nameof(Prezime): return ProveriTekst(Prezime);
            case nameof(DatumRodjenja):
                if (DatumRodjenja == null)
                {
                    return PorukaObavezno;
                }
                return DatumRodjenja.Value.Date > DateTime.Today ? "Datum rođenja ne sme biti u budućnosti." : null;
            case nameof(Telefon): return ProveriFormat(Telefon, Validacija.TelefonRegex, Validacija.TelefonOpis);
            case nameof(Email): return ProveriFormat(Email, Validacija.EmailRegex, Validacija.EmailOpis);
            case nameof(BrojLicneKarte):
                string? greska = ProveriFormat(BrojLicneKarte, Validacija.BrojLicneKarteRegex, Validacija.BrojLicneKarteOpis);
                if (greska == null && JeBrojLicneKarteZauzet != null && JeBrojLicneKarteZauzet(BrojLicneKarte.Trim()))
                {
                    greska = "Autor sa tim brojem lične karte već postoji.";
                }
                return greska;
            case nameof(GodineIskustva): return ProveriCeoBroj(GodineIskustva, 0, 80);
            case nameof(Ulica): return ProveriTekst(Ulica);
            case nameof(Broj): return ProveriTekst(Broj);
            case nameof(Grad): return ProveriTekst(Grad);
            case nameof(Drzava): return ProveriTekst(Drzava);
            default: return null;
        }
    }
}
