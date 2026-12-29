using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.DTO;

public class UpisKupovineDTO : OsnovniDTO
{
    public int PosetilacId { get; }
    public int KnjigaId { get; }
    public string Isbn { get; }
    public string NazivKnjige { get; }

    private string _ocena = string.Empty;
    public string Ocena
    {
        get => _ocena;
        set => Postavi(ref _ocena, value);
    }

    private DateTime? _datumKupovine = DateTime.Today;
    public DateTime? DatumKupovine
    {
        get => _datumKupovine;
        set => Postavi(ref _datumKupovine, value);
    }

    private string _komentar = string.Empty;
    public string Komentar
    {
        get => _komentar;
        set => Postavi(ref _komentar, value);
    }

    public UpisKupovineDTO(int posetilacId, KnjigaDTO knjiga)
    {
        PosetilacId = posetilacId;
        KnjigaId = knjiga.Id;
        Isbn = knjiga.Isbn;
        NazivKnjige = knjiga.Naziv;
    }

    public Kupovina ToKupovina()
    {
        return new Kupovina
        {
            PosetilacId = PosetilacId,
            KnjigaId = KnjigaId,
            Ocena = int.Parse(Ocena.Trim()),
            DatumKupovine = DatumKupovine ?? DateTime.Today,
            Komentar = Komentar.Trim()
        };
    }

    protected override string[] ValidiranaSvojstva => new[] { nameof(Ocena), nameof(DatumKupovine), nameof(Komentar) };

    protected override string? Validiraj(string svojstvo)
    {
        switch (svojstvo)
        {
            case nameof(Ocena):
                return ProveriCeoBroj(Ocena, Kupovina.MinOcena, Kupovina.MaxOcena);
            case nameof(DatumKupovine):
                if (DatumKupovine == null)
                {
                    return PorukaObavezno;
                }
                return DatumKupovine.Value.Date > DateTime.Today ? "Datum kupovine ne sme biti u budućnosti." : null;
            case nameof(Komentar):
                return Komentar.Contains('|') ? "Znak '|' nije dozvoljen." : null;
            default:
                return null;
        }
    }
}
