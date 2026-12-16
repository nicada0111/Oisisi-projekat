using SajamKnjiga.Core.Models;

namespace SajamKnjiga.Core.DAO;

public class DataContext
{
    public AdresaDAO Adrese { get; }
    public AutorDAO Autori { get; }
    public KnjigaDAO Knjige { get; }
    public PosetilacDAO Posetioci { get; }
    public KupovinaDAO Kupovine { get; }
    public IzdavacDAO Izdavaci { get; }

    public DataContext()
    {
        Adrese = new AdresaDAO();
        Autori = new AutorDAO();
        Knjige = new KnjigaDAO();
        Posetioci = new PosetilacDAO();
        Kupovine = new KupovinaDAO();
        Izdavaci = new IzdavacDAO();

        PoveziEntitete();
    }

    public void PoveziEntitete()
    {
        PoveziAutore();
        PoveziKnjige();
        PoveziPosetioce();
        PoveziKupovine();
        PoveziIzdavace();

        ObavestiPosmatrace();
    }

    private void ObavestiPosmatrace()
    {
        Adrese.ObavestiAkoJePromenjen();
        Autori.ObavestiAkoJePromenjen();
        Knjige.ObavestiAkoJePromenjen();
        Posetioci.ObavestiAkoJePromenjen();
        Kupovine.ObavestiAkoJePromenjen();
        Izdavaci.ObavestiAkoJePromenjen();
    }

    private void PoveziAutore()
    {
        foreach (var autor in Autori.GetAll())
        {
            autor.Adresa = Adrese.GetById(autor.AdresaId);
            autor.Knjige = new List<Knjiga>();
        }
    }

    private void PoveziKnjige()
    {
        foreach (var knjiga in Knjige.GetAll())
        {
            knjiga.Autori = new List<Autor>();
            foreach (int autorId in knjiga.AutoriIds)
            {
                var autor = Autori.GetById(autorId);
                if (autor != null)
                {
                    knjiga.Autori.Add(autor);
                    autor.Knjige.Add(knjiga);
                }
            }
        }
    }

    /// <summary>Posetilac -> adresa i lista želja, i obrnuto: knjiga -> posetioci koji je imaju na listi želja.</summary>
    private void PoveziPosetioce()
    {
        foreach (var knjiga in Knjige.GetAll())
        {
            knjiga.PosetiociListaZelja = new List<Posetilac>();
        }

        foreach (var posetilac in Posetioci.GetAll())
        {
            posetilac.Adresa = Adrese.GetById(posetilac.AdresaId);
            posetilac.ListaZelja = new List<Knjiga>();
            foreach (int knjigaId in posetilac.ListaZeljaIds)
            {
                var knjiga = Knjige.GetById(knjigaId);
                if (knjiga != null)
                {
                    posetilac.ListaZelja.Add(knjiga);
                    knjiga.PosetiociListaZelja.Add(posetilac);
                }
            }
        }
    }

    /// <summary>Kupovina -> posetilac i knjiga; posetilac -> njegove kupovine; knjiga -> posetioci koji su je kupili.</summary>
    private void PoveziKupovine()
    {
        foreach (var posetilac in Posetioci.GetAll())
        {
            posetilac.Kupovine = new List<Kupovina>();
        }
        foreach (var knjiga in Knjige.GetAll())
        {
            knjiga.Kupci = new List<Posetilac>();
        }

        foreach (var kupovina in Kupovine.GetAll())
        {
            kupovina.Posetilac = Posetioci.GetById(kupovina.PosetilacId);
            kupovina.Knjiga = Knjige.GetById(kupovina.KnjigaId);

            kupovina.Posetilac?.Kupovine.Add(kupovina);
            if (kupovina.Knjiga != null && kupovina.Posetilac != null
                && !kupovina.Knjiga.Kupci.Contains(kupovina.Posetilac))
            {
                kupovina.Knjiga.Kupci.Add(kupovina.Posetilac);
            }
        }
    }

    /// <summary>
    /// Knjiga -> izdavač; izdavač -> šef, knjige koje je izdao i autori tih knjiga.
    /// </summary>
    private void PoveziIzdavace()
    {
        foreach (var knjiga in Knjige.GetAll())
        {
            knjiga.Izdavac = Izdavaci.GetById(knjiga.IzdavacId);
        }

        foreach (var izdavac in Izdavaci.GetAll())
        {
            izdavac.Sef = Autori.GetById(izdavac.SefId);
            izdavac.Knjige = Knjige.GetAll().Where(k => k.IzdavacId == izdavac.Id).ToList();
            izdavac.Autori = izdavac.Knjige.SelectMany(k => k.Autori).Distinct().ToList();
        }
    }

    /// <summary>Upisuje sve entitete u njihove datoteke (poziva se pri zatvaranju aplikacije).</summary>
    public void SacuvajSve()
    {
        // Snimanje ne menja podatke, pa se posmatrači ne obaveštavaju.
        Adrese.SnimiDatoteku();
        Autori.SnimiDatoteku();
        Knjige.SnimiDatoteku();
        Posetioci.SnimiDatoteku();
        Kupovine.SnimiDatoteku();
        Izdavaci.SnimiDatoteku();
    }
}
