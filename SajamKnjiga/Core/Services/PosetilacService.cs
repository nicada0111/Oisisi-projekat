using System.Text.RegularExpressions;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;

namespace SajamKnjiga.Core.Services;


public class PosetilacService
{
    private readonly DataContext _context;

    public PosetilacService(DataContext context)
    {
        _context = context;
    }

    public List<Posetilac> GetAll()
    {
        return _context.Posetioci.GetAll();
    }

    public Posetilac? GetById(int id)
    {
        return _context.Posetioci.GetById(id);
    }


    public List<Posetilac> Pretrazi(string? upit)
    {
        return Pretraga.FiltrirajPosetioce(_context.Posetioci.GetAll(), upit);
    }

    public bool JeBrojClanskeKarteZauzet(string brojClanskeKarte, int izuzmiId = 0)
    {
        Posetilac? postojeci = _context.Posetioci.GetByBrojClanskeKarte(brojClanskeKarte);
        return postojeci != null && postojeci.Id != izuzmiId;
    }

    
    public List<int> GetKupljeneKnjigeIds(int posetilacId)
    {
        return _context.Kupovine.GetByPosetilac(posetilacId).Select(k => k.KnjigaId).ToList();
    }

   

    public List<Knjiga> GetKnjigeZaListuZelja(int posetilacId)
    {
        Posetilac? posetilac = _context.Posetioci.GetById(posetilacId);
        if (posetilac == null)
        {
            return new List<Knjiga>();
        }
        List<int> kupljene = GetKupljeneKnjigeIds(posetilacId);
        return _context.Knjige.GetAll()
            .Where(k => !kupljene.Contains(k.Id) && !posetilac.ListaZeljaIds.Contains(k.Id))
            .ToList();
    }

    public void DodajNaListuZelja(int posetilacId, int knjigaId)
    {
        Posetilac? posetilac = _context.Posetioci.GetById(posetilacId);
        if (posetilac == null)
        {
            throw new ValidacijaException($"Posetilac sa ID-jem {posetilacId} ne postoji.");
        }
        if (_context.Knjige.GetById(knjigaId) == null)
        {
            throw new ValidacijaException($"Knjiga sa ID-jem {knjigaId} ne postoji.");
        }
        if (GetKupljeneKnjigeIds(posetilacId).Contains(knjigaId))
        {
            throw new ValidacijaException("Posetilac je već kupio ovu knjigu.");
        }
        if (posetilac.ListaZeljaIds.Contains(knjigaId))
        {
            throw new ValidacijaException("Knjiga je već na listi želja posetioca.");
        }

        posetilac.ListaZeljaIds.Add(knjigaId);
        _context.Posetioci.Save();
        _context.PoveziEntitete();
    }

    public void UkloniSaListeZelja(int posetilacId, int knjigaId)
    {
        Posetilac? posetilac = _context.Posetioci.GetById(posetilacId);
        if (posetilac == null)
        {
            throw new ValidacijaException($"Posetilac sa ID-jem {posetilacId} ne postoji.");
        }
        if (!posetilac.ListaZeljaIds.Remove(knjigaId))
        {
            throw new ValidacijaException("Knjiga se ne nalazi na listi želja posetioca.");
        }
        _context.Posetioci.Save();
        _context.PoveziEntitete();
    }

    public Posetilac Dodaj(Posetilac posetilac)
    {
        Validiraj(posetilac);
        _context.Posetioci.Add(posetilac);
        _context.PoveziEntitete();
        return posetilac;
    }

   
    public void Izmeni(Posetilac posetilac)
    {
        Validiraj(posetilac);
        if (_context.Posetioci.Update(posetilac) == null)
        {
            throw new ValidacijaException($"Posetilac sa ID-jem {posetilac.Id} ne postoji.");
        }
        _context.PoveziEntitete();
    }

    
    public List<string> GetPosledicaBrisanja(int id)
    {
        List<string> posledice = new List<string>();
        int brojKupovina = _context.Kupovine.GetByPosetilac(id).Count;
        if (brojKupovina > 0)
        {
            posledice.Add($"Biće obrisano kupovina ovog posetioca: {brojKupovina}");
        }
        return posledice;
    }

   
    public void Obrisi(int id)
    {
        if (_context.Posetioci.GetById(id) == null)
        {
            throw new ValidacijaException($"Posetilac sa ID-jem {id} ne postoji.");
        }

        foreach (Kupovina kupovina in _context.Kupovine.GetByPosetilac(id))
        {
            _context.Kupovine.Delete(kupovina.Id);
        }

        _context.Posetioci.Delete(id);
        _context.PoveziEntitete();
    }

    
    private void Validiraj(Posetilac posetilac)
    {
        if (string.IsNullOrWhiteSpace(posetilac.Ime) || string.IsNullOrWhiteSpace(posetilac.Prezime))
        {
            throw new ValidacijaException("Ime i prezime posetioca su obavezni.");
        }
        if (posetilac.DatumRodjenja.Date > DateTime.Today)
        {
            throw new ValidacijaException("Datum rođenja ne sme biti u budućnosti.");
        }
        if (_context.Adrese.GetById(posetilac.AdresaId) == null)
        {
            throw new ValidacijaException($"Adresa sa ID-jem {posetilac.AdresaId} ne postoji.");
        }
        if (!Regex.IsMatch(posetilac.Email, Validacija.EmailRegex))
        {
            throw new ValidacijaException("E-mail adresa nije ispravna.");
        }
        if (!Regex.IsMatch(posetilac.BrojClanskeKarte, Validacija.BrojClanskeKarteRegex))
        {
            throw new ValidacijaException($"Broj članske karte nije ispravan ({Validacija.BrojClanskeKarteOpis}).");
        }
        if (JeBrojClanskeKarteZauzet(posetilac.BrojClanskeKarte, posetilac.Id))
        {
            throw new ValidacijaException($"Posetilac sa članskom kartom {posetilac.BrojClanskeKarte} već postoji.");
        }
        if (posetilac.TrenutnaGodinaClanstva < 1)
        {
            throw new ValidacijaException("Godina članstva mora biti najmanje 1.");
        }

        List<int> kupljene = GetKupljeneKnjigeIds(posetilac.Id);
        foreach (int knjigaId in posetilac.ListaZeljaIds)
        {
            if (_context.Knjige.GetById(knjigaId) == null)
            {
                throw new ValidacijaException($"Knjiga sa ID-jem {knjigaId} ne postoji.");
            }
            if (kupljene.Contains(knjigaId))
            {
                throw new ValidacijaException($"Knjiga sa ID-jem {knjigaId} je već kupljena i ne može biti na listi želja.");
            }
        }
    }
}
