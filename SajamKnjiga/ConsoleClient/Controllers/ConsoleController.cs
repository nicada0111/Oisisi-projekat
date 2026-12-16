using SajamKnjiga.ConsoleClient.ConsoleView;
using SajamKnjiga.ConsoleClient.Utils;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.Core.Services;

namespace SajamKnjiga.ConsoleClient.Controllers;

public class ConsoleController
{
    private readonly DataContext _context;

    private readonly AdresaConsoleView _adresaConsoleView;
    private readonly AutorConsoleView _autorConsoleView;
    private readonly KnjigaConsoleView _knjigaConsoleView;
    private readonly PosetilacController _posetilacController;
    private readonly KupovinaController _kupovinaController;
    private readonly IzdavacController _izdavacController;

    public ConsoleController(DataContext context)
    {
        _context = context;
        AdresaService adresaService = new AdresaService(context);
        AutorService autorService = new AutorService(context);
        KnjigaService knjigaService = new KnjigaService(context);
        PosetilacService posetilacService = new PosetilacService(context);
        KupovinaService kupovinaService = new KupovinaService(context);
        IzdavacService izdavacService = new IzdavacService(context);

        _adresaConsoleView = new AdresaConsoleView(adresaService);
        _autorConsoleView = new AutorConsoleView(autorService, _adresaConsoleView);
        _izdavacController = new IzdavacController(izdavacService, _autorConsoleView);
        _knjigaConsoleView = new KnjigaConsoleView(knjigaService, izdavacService, _autorConsoleView);
        _posetilacController = new PosetilacController(posetilacService, _adresaConsoleView, _knjigaConsoleView);
        _kupovinaController = new KupovinaController(kupovinaService, _posetilacController, _knjigaConsoleView);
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
                    _posetilacController.Pokreni();
                    break;
                case 2:
                    _autorConsoleView.Pokreni();
                    break;
                case 3:
                    _knjigaConsoleView.Pokreni();
                    break;
                case 4:
                    _kupovinaController.Pokreni();
                    break;
                case 5:
                    _izdavacController.Pokreni();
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
