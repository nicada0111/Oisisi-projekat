using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.DTO;


public class IzdavacDTO : OsnovniDTO
{
    public int Id { get; set; }

    private string _sifra = string.Empty;
    public string Sifra
    {
        get => _sifra;
        set => Postavi(ref _sifra, value);
    }

    private string _naziv = string.Empty;
    public string Naziv
    {
        get => _naziv;
        set => Postavi(ref _naziv, value);
    }

    
    private int _sefId;
    public int SefId
    {
        get => _sefId;
        set => Postavi(ref _sefId, value);
    }

    public string SefImePrezime { get; } = string.Empty;
    public int BrojKnjiga { get; }
    public int BrojAutora { get; }

    
    public Func<string, bool>? JeSifraZauzeta { get; set; }

    public IzdavacDTO()
    {
    }

    public IzdavacDTO(Izdavac izdavac)
    {
        Id = izdavac.Id;
        _sifra = izdavac.Sifra;
        _naziv = izdavac.Naziv;
        _sefId = izdavac.SefId;
        SefImePrezime = izdavac.Sef?.ImePrezime ?? string.Empty;
        BrojKnjiga = izdavac.Knjige.Count;
        BrojAutora = izdavac.Autori.Count;
    }

    public Izdavac ToIzdavac()
    {
        return new Izdavac
        {
            Id = Id,
            Sifra = Sifra.Trim(),
            Naziv = Naziv.Trim(),
            SefId = SefId
        };
    }


    protected override string[] ValidiranaSvojstva => new[] { nameof(Sifra), nameof(Naziv) };

    protected override string? Validiraj(string svojstvo)
    {
        switch (svojstvo)
        {
            case nameof(Sifra):
                string? greska = ProveriTekst(Sifra);
                if (greska == null && JeSifraZauzeta != null && JeSifraZauzeta(Sifra.Trim()))
                {
                    greska = "Izdavač sa tom šifrom već postoji.";
                }
                return greska;
            case nameof(Naziv):
                return ProveriTekst(Naziv);
            default:
                return null;
        }
    }
}
