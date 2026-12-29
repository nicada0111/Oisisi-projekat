using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.Core.Controller;

public class KnjigaController
{
    public const int MinGodinaIzdanja = KnjigaService.MinGodinaIzdanja;

    private readonly KnjigaService _knjigaService;
    private readonly IzdavacService _izdavacService;
    private readonly DataContext _context;

    public KnjigaController(DataContext context)
    {
        _context = context;
        _knjigaService = new KnjigaService(context);
        _izdavacService = new IzdavacService(context);
    }
    public List<Knjiga> GetAll()
    {
        return _knjigaService.GetAll();
    }

    public Knjiga? GetById(int id)
    {
        return _knjigaService.GetById(id);
    }

    public List<Knjiga> Pretrazi(string? upit)
    {
        return _knjigaService.Pretrazi(upit);
    }

    public List<Knjiga> Pretrazi(IEnumerable<Knjiga> izvor, string? upit)
    {
        return Pretraga.FiltrirajKnjige(izvor, upit);
    }

    public bool JeIsbnZauzet(string isbn, int izuzmiId = 0)
    {
        return _knjigaService.JeIsbnZauzet(isbn, izuzmiId);
    }
    public List<Izdavac> GetIzdavaci()
    {
        return _izdavacService.GetAll();
    }

    public Knjiga Dodaj(Knjiga knjiga)
    {
        return _knjigaService.Dodaj(knjiga);
    }

    public void Izmeni(Knjiga knjiga)
    {
        _knjigaService.Izmeni(knjiga);
    }
    public List<string> GetPosledicaBrisanja(int id)
    {
        return _knjigaService.GetPosledicaBrisanja(id);
    }

    public void Obrisi(int id)
    {
        _knjigaService.Obrisi(id);
    }
    public void Subscribe(IObserver observer)
    {
        _context.Knjige.Subject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _context.Knjige.Subject.Unsubscribe(observer);
    }
}
