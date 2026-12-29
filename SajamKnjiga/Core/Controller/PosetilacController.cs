using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Services;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.Core.Controller;


public class PosetilacController
{
    private readonly PosetilacService _posetilacService;
    private readonly AdresaService _adresaService;
    private readonly KupovinaService _kupovinaService;
    private readonly DataContext _context;

    public PosetilacController(DataContext context)
    {
        _context = context;
        _posetilacService = new PosetilacService(context);
        _adresaService = new AdresaService(context);
        _kupovinaService = new KupovinaService(context);
    }

    public List<Posetilac> GetAll()
    {
        return _posetilacService.GetAll();
    }

    public Posetilac? GetById(int id)
    {
        return _posetilacService.GetById(id);
    }

    public List<Posetilac> Pretrazi(string? upit)
    {
        return _posetilacService.Pretrazi(upit);
    }

    public List<Posetilac> Pretrazi(IEnumerable<Posetilac> posetioci, string? upit)
    {
        return Pretraga.FiltrirajPosetioce(posetioci, upit);
    }

    public bool JeBrojClanskeKarteZauzet(string brojClanskeKarte, int izuzmiId = 0)
    {
        return _posetilacService.JeBrojClanskeKarteZauzet(brojClanskeKarte, izuzmiId);
    }

    public List<int> GetKupljeneKnjigeIds(int posetilacId)
    {
        return _posetilacService.GetKupljeneKnjigeIds(posetilacId);
    }


    public Posetilac Dodaj(Posetilac posetilac)
    {
        return _posetilacService.Dodaj(posetilac);
    }

    
    public Posetilac Dodaj(Posetilac posetilac, Adresa adresa)
    {
        _adresaService.Dodaj(adresa);
        posetilac.AdresaId = adresa.Id;
        try
        {
            return _posetilacService.Dodaj(posetilac);
        }
        catch
        {
            _adresaService.Obrisi(adresa.Id);
            throw;
        }
    }


    public void Izmeni(Posetilac posetilac)
    {
        _posetilacService.Izmeni(posetilac);
    }

    
    public void Izmeni(Posetilac posetilac, Adresa adresa)
    {
        Adresa? stara = _adresaService.GetById(posetilac.AdresaId);
        adresa.Id = posetilac.AdresaId;
        _adresaService.Izmeni(adresa);
        try
        {
            _posetilacService.Izmeni(posetilac);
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


    public List<string> GetPosledicaBrisanja(int id)
    {
        return _posetilacService.GetPosledicaBrisanja(id);
    }

    public void Obrisi(int id)
    {
        _posetilacService.Obrisi(id);
    }

    public List<Knjiga> GetKnjigeZaListuZelja(int posetilacId)
    {
        return _posetilacService.GetKnjigeZaListuZelja(posetilacId);
    }

    public void DodajNaListuZelja(int posetilacId, int knjigaId)
    {
        _posetilacService.DodajNaListuZelja(posetilacId, knjigaId);
    }

    public void UkloniSaListeZelja(int posetilacId, int knjigaId)
    {
        _posetilacService.UkloniSaListeZelja(posetilacId, knjigaId);
    }

    public Kupovina UpisiKupovinu(Kupovina kupovina)
    {
        return _kupovinaService.Dodaj(kupovina);
    }

    public void PonistiKupovinu(int kupovinaId)
    {
        _kupovinaService.Ponisti(kupovinaId);
    }


    public void Subscribe(IObserver observer)
    {
        _context.Posetioci.Subject.Subscribe(observer);
        _context.Kupovine.Subject.Subscribe(observer);
    }

    public void Unsubscribe(IObserver observer)
    {
        _context.Posetioci.Subject.Unsubscribe(observer);
        _context.Kupovine.Subject.Unsubscribe(observer);
    }
}
