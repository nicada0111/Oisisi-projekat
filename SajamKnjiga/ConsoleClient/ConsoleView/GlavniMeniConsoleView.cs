using SajamKnjiga.ConsoleClient.Utils;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.DAO;

namespace SajamKnjiga.ConsoleClient.ConsoleView;


public class GlavniMeniConsoleView
{
    private readonly DataContext _context;

    private readonly AdresaConsoleView _adresaConsoleView;
    private readonly AutorConsoleView _autorConsoleView;
    private readonly KnjigaConsoleView _knjigaConsoleView;
    private readonly PosetilacConsoleView _posetilacConsoleView;
    private readonly KupovinaConsoleView _kupovinaConsoleView;
    private readonly IzdavacConsoleView _izdavacConsoleView;

    public GlavniMeniConsoleView(DataContext context)
    {
        _context = context;

        AdresaController adresaController = new AdresaController(context);
        AutorController autorController = new AutorController(context);
        KnjigaController knjigaController = new KnjigaController(context);
        PosetilacController posetilacController = new PosetilacController(context);
        KupovinaController kupovinaController = new KupovinaController(context);
        IzdavacController izdavacController = new IzdavacController(context);

        _adresaConsoleView = new AdresaConsoleView(adresaController);
        _autorConsoleView = new AutorConsoleView(autorController, _adresaConsoleView);
        _izdavacConsoleView = new IzdavacConsoleView(izdavacController, _autorConsoleView);
        _knjigaConsoleView = new KnjigaConsoleView(knjigaController, _autorConsoleView);
        _posetilacConsoleView = new PosetilacConsoleView(posetilacController, _adresaConsoleView, _knjigaConsoleView);
        _kupovinaConsoleView = new KupovinaConsoleView(kupovinaController, _posetilacConsoleView, _knjigaConsoleView);
    }

    public void Pokreni()
    {
        while (true)
        {
            Unos.Naslov("SAJAM KNJIGA - GLAVNI MENI");
            Console.WriteLine("1. Posetioci");
            Console.WriteLine("2. Autori");
            Console.WriteLine("3. Knjige");
            Console.WriteLine("4. Kupovine");
            Console.WriteLine("5. Izdavači");
            Console.WriteLine("6. Adrese");
            Console.WriteLine("0. Izlaz");

            int izbor = Unos.CeoBroj("Izaberite opciju", 0, 6);
            switch (izbor)
            {
                case 0:
                    _context.SacuvajSve();
                    Unos.Uspeh("Podaci su sačuvani. Doviđenja!");
                    return;
                case 1:
                    _posetilacConsoleView.Pokreni();
                    break;
                case 2:
                    _autorConsoleView.Pokreni();
                    break;
                case 3:
                    _knjigaConsoleView.Pokreni();
                    break;
                case 4:
                    _kupovinaConsoleView.Pokreni();
                    break;
                case 5:
                    _izdavacConsoleView.Pokreni();
                    break;
                case 6:
                    _adresaConsoleView.Pokreni();
                    break;
                default:
                    Unos.Greska("Nepostojeća opcija.");
                    break;
            }
        }
    }
}
