using System.Text;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.Utils;

public static class Pretraga
{
    public const char SeparatorReci = ',';

    private static readonly Dictionary<char, string> Cirilica = new Dictionary<char, string>
    {
        ['а'] = "a", ['б'] = "b", ['в'] = "v", ['г'] = "g", ['д'] = "d", ['ђ'] = "đ", ['е'] = "e",
        ['ж'] = "ž", ['з'] = "z", ['и'] = "i", ['ј'] = "j", ['к'] = "k", ['л'] = "l", ['љ'] = "lj",
        ['м'] = "m", ['н'] = "n", ['њ'] = "nj", ['о'] = "o", ['п'] = "p", ['р'] = "r", ['с'] = "s",
        ['т'] = "t", ['ћ'] = "ć", ['у'] = "u", ['ф'] = "f", ['х'] = "h", ['ц'] = "c", ['ч'] = "č",
        ['џ'] = "dž", ['ш'] = "š"
    };

    public static string Normalizuj(string? tekst)
    {
        StringBuilder rezultat = new StringBuilder();
        foreach (char znak in (tekst ?? string.Empty).Trim().ToLowerInvariant())
        {
            if (Cirilica.TryGetValue(znak, out string? latinica))
            {
                rezultat.Append(latinica);
            }
            else
            {
                rezultat.Append(znak);
            }
        }
        return rezultat.ToString();
    }

    public static List<string> RazdvojiUpit(string? upit)
    {
        return (upit ?? string.Empty)
            .Split(SeparatorReci, StringSplitOptions.TrimEntries)
            .Select(Normalizuj)
            .ToList();
    }

    public static bool JePrazanUpit(string? upit)
    {
        return string.IsNullOrWhiteSpace(upit);
    }

    public static bool Sadrzi(string? tekst, string normalizovaniDeo)
    {
        return Normalizuj(tekst).Contains(normalizovaniDeo);
    }

    public static List<Posetilac> FiltrirajPosetioce(IEnumerable<Posetilac> posetioci, string? upit)
    {
        if (JePrazanUpit(upit))
        {
            return posetioci.ToList();
        }

        List<string> reci = RazdvojiUpit(upit);
        if (reci.Count > 3 || reci[0].Length == 0)
        {
            return new List<Posetilac>();
        }

        switch (reci.Count)
        {
            case 1:
                return posetioci.Where(p => Sadrzi(p.Prezime, reci[0])).ToList();
            case 2:
                return posetioci.Where(p => Sadrzi(p.Prezime, reci[0]) && Sadrzi(p.Ime, reci[1])).ToList();
            default:
                return posetioci.Where(p => Sadrzi(p.BrojClanskeKarte, reci[0])
                                            && Sadrzi(p.Ime, reci[1])
                                            && Sadrzi(p.Prezime, reci[2])).ToList();
        }
    }

    public static List<Autor> FiltrirajAutore(IEnumerable<Autor> autori, string? upit)
    {
        if (JePrazanUpit(upit))
        {
            return autori.ToList();
        }

        List<string> reci = RazdvojiUpit(upit);
        if (reci.Count > 2 || reci[0].Length == 0)
        {
            return new List<Autor>();
        }

        if (reci.Count == 1)
        {
            return autori.Where(a => Sadrzi(a.Prezime, reci[0])).ToList();
        }
        return autori.Where(a => Sadrzi(a.Prezime, reci[0]) && Sadrzi(a.Ime, reci[1])).ToList();
    }

    public static List<Knjiga> FiltrirajKnjige(IEnumerable<Knjiga> knjige, string? upit)
    {
        if (JePrazanUpit(upit))
        {
            return knjige.ToList();
        }

        string deo = Normalizuj(upit);
        string deoIsbn = BezCrtica(deo);
        return knjige.Where(k => Sadrzi(k.Naziv, deo)
                                 || (deoIsbn.Length > 0 && BezCrtica(Normalizuj(k.Isbn)).Contains(deoIsbn)))
                     .ToList();
    }

    private static string BezCrtica(string tekst)
    {
        return tekst.Replace("-", string.Empty).Replace(" ", string.Empty);
    }
}
