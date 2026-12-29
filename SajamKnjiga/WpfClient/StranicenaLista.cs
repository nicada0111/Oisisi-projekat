using System.ComponentModel;

namespace SajamKnjiga.WpfClient;

public class StranicenaLista<T>
{
    public const int VelicinaStrane = 16;

    private List<T> _stavke = new List<T>();
    private Func<T, object>? _kljuc;

    public string? KolonaSortiranja { get; private set; }
    public ListSortDirection Smer { get; private set; } = ListSortDirection.Ascending;
    public int Strana { get; private set; } = 1;

    public int UkupnoStavki => _stavke.Count;
    public int BrojStrana => Math.Max(1, (_stavke.Count + VelicinaStrane - 1) / VelicinaStrane);
    public bool ImaPrethodnu => Strana > 1;
    public bool ImaSledecu => Strana < BrojStrana;

    public void Postavi(IEnumerable<T> stavke)
    {
        _stavke = Sortiraj(stavke);
        Strana = Math.Clamp(Strana, 1, BrojStrana);
    }

    public void SortirajPo(string kolona, Func<T, object> kljuc)
    {
        bool istaKolona = kolona == KolonaSortiranja;
        Smer = istaKolona && Smer == ListSortDirection.Ascending
            ? ListSortDirection.Descending
            : ListSortDirection.Ascending;
        KolonaSortiranja = kolona;
        _kljuc = kljuc;
        _stavke = Sortiraj(_stavke);
        Strana = 1;
    }

    public void PrvaStrana()
    {
        Strana = 1;
    }

    public void Prethodna()
    {
        if (ImaPrethodnu)
        {
            Strana--;
        }
    }

    public void Sledeca()
    {
        if (ImaSledecu)
        {
            Strana++;
        }
    }

    public List<T> TrenutnaStrana()
    {
        return _stavke.Skip((Strana - 1) * VelicinaStrane).Take(VelicinaStrane).ToList();
    }

    private List<T> Sortiraj(IEnumerable<T> stavke)
    {
        if (_kljuc == null)
        {
            return stavke.ToList();
        }
        return Smer == ListSortDirection.Ascending
            ? stavke.OrderBy(_kljuc, Comparer<object>.Default).ToList()
            : stavke.OrderByDescending(_kljuc, Comparer<object>.Default).ToList();
    }
}
