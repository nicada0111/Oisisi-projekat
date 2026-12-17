using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.DAO;

namespace SajamKnjiga.WpfClient;

public class Kontroleri
{
    private readonly DataContext _context;

    public PosetilacController Posetioci { get; }
    public AutorController Autori { get; }
    public KnjigaController Knjige { get; }
    public IzdavacController Izdavaci { get; }

    public Kontroleri(DataContext context)
    {
        _context = context;
        Posetioci = new PosetilacController(context);
        Autori = new AutorController(context);
        Knjige = new KnjigaController(context);
        Izdavaci = new IzdavacController(context);
    }

    public void SacuvajSve()
    {
        _context.SacuvajSve();
    }
}
