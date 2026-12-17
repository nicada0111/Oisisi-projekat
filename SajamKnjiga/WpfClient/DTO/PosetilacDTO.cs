using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.DTO;


public class PosetilacDTO : OsnovniDTO
{
    public const string StatusRedovan = "Redovan";
    public const string StatusVip = "VIP";

    public int Id { get; set; }
    public int AdresaId { get; set; }

    public List<int> ListaZeljaIds { get; set; } = new List<int>();

    private string _brojClanskeKarte = string.Empty;
    public string BrojClanskeKarte
    {
        get => _brojClanskeKarte;
        set => Postavi(ref _brojClanskeKarte, value);
    }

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

    private string _trenutnaGodinaClanstva = "1";
    public string TrenutnaGodinaClanstva
    {
        get => _trenutnaGodinaClanstva;
        set => Postavi(ref _trenutnaGodinaClanstva, value);
    }

    private string _statusTekst = StatusRedovan;
    public string StatusTekst
    {
        get => _statusTekst;
        set => Postavi(ref _statusTekst, value);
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

    public string AdresaTekst => $"{Ulica} {Broj}, {Grad}, {Drzava}";

    public PosetilacDTO()
    {
    }

    public PosetilacDTO(Posetilac posetilac)
    {
        Id = posetilac.Id;
        AdresaId = posetilac.AdresaId;
        ListaZeljaIds = new List<int>(posetilac.ListaZeljaIds);
        _brojClanskeKarte = posetilac.BrojClanskeKarte;
        _ime = posetilac.Ime;
        _prezime = posetilac.Prezime;
        _datumRodjenja = posetilac.DatumRodjenja;
        _telefon = posetilac.Telefon;
        _email = posetilac.Email;
        _trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva.ToString();
        _statusTekst = posetilac.Status == StatusPosetioca.V ? StatusVip : StatusRedovan;
        if (posetilac.Adresa != null)
        {
            _ulica = posetilac.Adresa.Ulica;
            _broj = posetilac.Adresa.Broj;
            _grad = posetilac.Adresa.Grad;
            _drzava = posetilac.Adresa.Drzava;
        }
    }
}
