using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controller;

public class AdresaController
{
    private readonly AdresaService _adresaService;
    private readonly DataContext _context;

    public AdresaController(DataContext context)
    {
        _context = context;
        _adresaService = new AdresaService(context);
    }

    public List<Adresa> GetAll()
    {
        return _adresaService.GetAll();
    }

    public Adresa? GetById(int id)
    {
        return _adresaService.GetById(id);
    }
    public List<string> GetStanari(int adresaId)
    {
        return _adresaService.GetStanari(adresaId);
    }

    public Adresa Dodaj(Adresa adresa)
    {
        return _adresaService.Dodaj(adresa);
    }

    public void Izmeni(Adresa adresa)
    {
        _adresaService.Izmeni(adresa);
    }

    public void Obrisi(int id)
    {
        _adresaService.Obrisi(id);
    }

    public void Subscribe(IObserver observer)
    {
        _context.Adrese.Subject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _context.Adrese.Subject.Unsubscribe(observer);
    }
}
