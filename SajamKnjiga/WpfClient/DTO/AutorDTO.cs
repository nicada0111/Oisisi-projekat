using SajamKnjiga.Core.Models;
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
}
