using System.Globalization;
using SajamKnjiga.Core.Models;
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
    }
}
