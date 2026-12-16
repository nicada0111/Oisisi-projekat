using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.Core.Controller;

public class KupovinaController
{
    private readonly KupovinaService _kupovinaService;
    private readonly DataContext _context;

    public KupovinaController(DataContext context)
    {
        _context = context;
        _kupovinaService = new KupovinaService(context);
    }

    public List<Kupovina> GetAll()
    {
        return _kupovinaService.GetAll();
    }

    public Kupovina? GetById(int id)
    {
        return _kupovinaService.GetById(id);
    }

    public Kupovina Dodaj(Kupovina kupovina)
    {
        return _kupovinaService.Dodaj(kupovina);
    }

    public void Izmeni(Kupovina kupovina)
    {
        _kupovinaService.Izmeni(kupovina);
    }

    public List<string> GetPosledicaBrisanja(int id)
    {
        return _kupovinaService.GetPosledicaBrisanja(id);
    }

    public void Obrisi(int id)
    {
        _kupovinaService.Obrisi(id);
    }

    public void Subscribe(IObserver observer)
    {
        _context.Kupovine.Subject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _context.Kupovine.Subject.Unsubscribe(observer);
    }
}
