using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controller;

public class IzdavacController
{
    private readonly IzdavacService _izdavacService;
    private readonly AutorService _autorService;
    private readonly DataContext _context;

    public IzdavacController(DataContext context)
    {
        _context = context;
        _izdavacService = new IzdavacService(context);
        _autorService = new AutorService(context);
    }

    public List<Izdavac> GetAll()
    {
        return _izdavacService.GetAll();
    }

    public Izdavac? GetById(int id)
    {
        return _izdavacService.GetById(id);
    }

    public bool JeSifraZauzeta(string sifra, int izuzmiId = 0)
    {
        return _izdavacService.JeSifraZauzeta(sifra, izuzmiId);
    }

    public List<Autor> GetMoguciSefovi()
    {
        return _autorService.GetAll()
            .Where(a => a.GodineIskustva >= Izdavac.MinGodinaIskustvaSefa)
            .ToList();
    }

    public Izdavac Dodaj(Izdavac izdavac)
    {
        return _izdavacService.Dodaj(izdavac);
    }

    public void Izmeni(Izdavac izdavac)
    {
        _izdavacService.Izmeni(izdavac);
    }

    public List<string> GetPosledicaBrisanja(int id)
    {
        return _izdavacService.GetPosledicaBrisanja(id);
    }

    public void Obrisi(int id)
    {
        _izdavacService.Obrisi(id);
    }

    public void Subscribe(IObserver observer)
    {
        _context.Izdavaci.Subject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _context.Izdavaci.Subject.Unsubscribe(observer);
    }
}
