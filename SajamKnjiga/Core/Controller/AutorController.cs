using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.Core.Controller;

public class AutorController
{
    private readonly AutorService _autorService;
    private readonly AdresaService _adresaService;
    private readonly DataContext _context;

    public AutorController(DataContext context)
    {
        _context = context;
        _autorService = new AutorService(context);
        _adresaService = new AdresaService(context);
    }

    public List<Autor> GetAll()
    {
        return _autorService.GetAll();
    }

    public Autor? GetById(int id)
    {
        return _autorService.GetById(id);
    }

    public List<Autor> Pretrazi(string? upit)
    {
        return _autorService.Pretrazi(upit);
    }

    public List<Autor> Pretrazi(IEnumerable<Autor> izvor, string? upit)
    {
        return Pretraga.FiltrirajAutore(izvor, upit);
    }

    public bool JeBrojLicneKarteZauzet(string brojLicneKarte, int izuzmiId = 0)
    {
        return _autorService.JeBrojLicneKarteZauzet(brojLicneKarte, izuzmiId);
    }

    public Autor Dodaj(Autor autor)
    {
        return _autorService.Dodaj(autor);
    }
    public Autor Dodaj(Autor autor, Adresa adresa)
    {
        _adresaService.Dodaj(adresa);
        autor.AdresaId = adresa.Id;
        try
        {
            return _autorService.Dodaj(autor);
        }
        catch
        {
            _adresaService.Obrisi(adresa.Id);
            throw;
        }
    }

    public void Izmeni(Autor autor)
    {
        _autorService.Izmeni(autor);
    }

    public void Izmeni(Autor autor, Adresa adresa)
    {
        Adresa? stara = _adresaService.GetById(autor.AdresaId);
        adresa.Id = autor.AdresaId;
        _adresaService.Izmeni(adresa);
        try
        {
            _autorService.Izmeni(autor);
        }
        catch
        {
            if (stara != null)
            {
                _adresaService.Izmeni(stara);
            }
            throw;
        }
    }
    public List<Knjiga> GetKnjigeKojeNisuAutorove(int autorId)
    {
        return _autorService.GetKnjigeKojeNisuAutorove(autorId);
    }

    public void DodajKnjigu(int autorId, int knjigaId)
    {
        _autorService.DodajKnjigu(autorId, knjigaId);
    }

    public void UkloniKnjigu(int autorId, int knjigaId)
    {
        _autorService.UkloniKnjigu(autorId, knjigaId);
    }

    public List<string> GetPosledicaBrisanja(int id)
    {
        return _autorService.GetPosledicaBrisanja(id);
    }

    public void Obrisi(int id)
    {
        _autorService.Obrisi(id);
    }
    public void Subscribe(IObserver observer)
    {
        _context.Autori.Subject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _context.Autori.Subject.Unsubscribe(observer);
    }
}
