using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;


public partial class GlavniProzor : Window, IObserver
{
    private enum Tab { Posetioci, Autori, Knjige }

    private readonly Kontroleri _kontroleri;

    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();
    public ObservableCollection<AutorDTO> Autori { get; } = new ObservableCollection<AutorDTO>();
    public ObservableCollection<KnjigaDTO> Knjige { get; } = new ObservableCollection<KnjigaDTO>();

    public PosetilacDTO? IzabraniPosetilac { get; set; }
    public AutorDTO? IzabraniAutor { get; set; }
    public KnjigaDTO? IzabranaKnjiga { get; set; }
    private readonly DispatcherTimer _sat = new DispatcherTimer();
    private string _upitPosetilaca = string.Empty;
    private readonly StranicenaLista<Posetilac> _stranePosetilaca = new StranicenaLista<Posetilac>();
    private string _upitAutora = string.Empty;
    private string _upitKnjiga = string.Empty;
    private readonly StranicenaLista<Autor> _straneAutora = new StranicenaLista<Autor>();
    private readonly StranicenaLista<Knjiga> _straneKnjiga = new StranicenaLista<Knjiga>();

    public GlavniProzor(Kontroleri kontroleri)
    {
        InitializeComponent();
        DataContext = this;
        _kontroleri = kontroleri;

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        PodesiStatusnuTraku();
        PodesiKomande();

        _kontroleri.Posetioci.Subscribe(this);
        _kontroleri.Autori.Subscribe(this);
        _kontroleri.Knjige.Subscribe(this);
        Update();

        Closing += (sender, e) => _kontroleri.SacuvajSve();
    }


    public void Update()
    {
        OsveziPosetioce();
        OsveziAutore();
        OsveziKnjige();
    }

    private void OsveziPosetioce()
    {
        _stranePosetilaca.Postavi(_kontroleri.Posetioci.Pretrazi(_upitPosetilaca));
        Posetioci.Clear();
        foreach (Posetilac posetilac in _stranePosetilaca.TrenutnaStrana())
        {
            Posetioci.Add(new PosetilacDTO(posetilac));
        }
        PrikaziStranicenje(dgPosetioci, _stranePosetilaca, tbStranaPosetilaca, btnPrethodnaPosetioci, btnSledecaPosetioci);
    }

    private static void PrikaziStranicenje<T>(DataGrid tabela, StranicenaLista<T> lista, TextBlock tekst,
        Button prethodna, Button sledeca)
    {
        foreach (DataGridColumn kolona in tabela.Columns)
        {
            kolona.SortDirection = kolona.SortMemberPath == lista.KolonaSortiranja ? lista.Smer : null;
        }
        tekst.Text = $"Strana {lista.Strana} od {lista.BrojStrana} (ukupno: {lista.UkupnoStavki})";
        prethodna.IsEnabled = lista.ImaPrethodnu;
        sledeca.IsEnabled = lista.ImaSledecu;
    }

    private void SortiranjePosetilaca(object sender, DataGridSortingEventArgs e)
    {
        e.Handled = true;
        Func<Posetilac, object>? kljuc = KljucSortiranjaPosetilaca(e.Column.SortMemberPath);
        if (kljuc == null)
        {
            return;
        }
        _stranePosetilaca.SortirajPo(e.Column.SortMemberPath, kljuc);
        OsveziPosetioce();
    }

    private static Func<Posetilac, object>? KljucSortiranjaPosetilaca(string kolona)
    {
        switch (kolona)
        {
            case nameof(PosetilacDTO.BrojClanskeKarte): return p => Formati.PrirodniKljuc(p.BrojClanskeKarte);
            case nameof(PosetilacDTO.Ime): return p => p.Ime;
            case nameof(PosetilacDTO.Prezime): return p => p.Prezime;
            case nameof(PosetilacDTO.TrenutnaGodinaClanstva): return p => p.TrenutnaGodinaClanstva;
            case nameof(PosetilacDTO.StatusTekst): return p => p.Status.ToString();
            case nameof(PosetilacDTO.ProsecnaOcena): return p => p.ProsecnaOcena;
            default: return null;
        }
    }

    private void PrethodnaPosetioci_Click(object sender, RoutedEventArgs e)
    {
        _stranePosetilaca.Prethodna();
        OsveziPosetioce();
    }

    private void SledecaPosetioci_Click(object sender, RoutedEventArgs e)
    {
        _stranePosetilaca.Sledeca();
        OsveziPosetioce();
    }

    private void OsveziAutore()
    {
        _straneAutora.Postavi(_kontroleri.Autori.Pretrazi(_upitAutora));
        Autori.Clear();
        foreach (Autor autor in _straneAutora.TrenutnaStrana())
        {
            Autori.Add(new AutorDTO(autor));
        }
        PrikaziStranicenje(dgAutori, _straneAutora, tbStranaAutora, btnPrethodnaAutori, btnSledecaAutori);
    }

    private void OsveziKnjige()
    {
        _straneKnjiga.Postavi(_kontroleri.Knjige.Pretrazi(_upitKnjiga));
        Knjige.Clear();
        foreach (Knjiga knjiga in _straneKnjiga.TrenutnaStrana())
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
        PrikaziStranicenje(dgKnjige, _straneKnjiga, tbStranaKnjiga, btnPrethodnaKnjige, btnSledecaKnjige);
    }

    private void SortiranjeAutora(object sender, DataGridSortingEventArgs e)
    {
        e.Handled = true;
        Func<Autor, object>? kljuc = KljucSortiranjaAutora(e.Column.SortMemberPath);
        if (kljuc == null)
        {
            return;
        }
        _straneAutora.SortirajPo(e.Column.SortMemberPath, kljuc);
        OsveziAutore();
    }

    private static Func<Autor, object>? KljucSortiranjaAutora(string kolona)
    {
        switch (kolona)
        {
            case nameof(AutorDTO.Ime): return a => a.Ime;
            case nameof(AutorDTO.Prezime): return a => a.Prezime;
            case nameof(AutorDTO.Email): return a => a.Email;
            default: return null;
        }
    }

    private void SortiranjeKnjiga(object sender, DataGridSortingEventArgs e)
    {
        e.Handled = true;
        Func<Knjiga, object>? kljuc = KljucSortiranjaKnjiga(e.Column.SortMemberPath);
        if (kljuc == null)
        {
            return;
        }
        _straneKnjiga.SortirajPo(e.Column.SortMemberPath, kljuc);
        OsveziKnjige();
    }

    private static Func<Knjiga, object>? KljucSortiranjaKnjiga(string kolona)
    {
        switch (kolona)
        {
            case nameof(KnjigaDTO.Isbn): return k => Formati.PrirodniKljuc(k.Isbn);
            case nameof(KnjigaDTO.Naziv): return k => k.Naziv;
            case nameof(KnjigaDTO.Cena): return k => k.Cena;
            case nameof(KnjigaDTO.GodinaIzdanja): return k => k.GodinaIzdanja;
            case nameof(KnjigaDTO.Zanr): return k => k.Zanr;
            default: return null;
        }
    }

    private void PrethodnaAutori_Click(object sender, RoutedEventArgs e)
    {
        _straneAutora.Prethodna();
        OsveziAutore();
    }

    private void SledecaAutori_Click(object sender, RoutedEventArgs e)
    {
        _straneAutora.Sledeca();
        OsveziAutore();
    }

    private void PrethodnaKnjige_Click(object sender, RoutedEventArgs e)
    {
        _straneKnjiga.Prethodna();
        OsveziKnjige();
    }

    private void SledecaKnjige_Click(object sender, RoutedEventArgs e)
    {
        _straneKnjiga.Sledeca();
        OsveziKnjige();
    }


    private void PodesiKomande()
    {
        
        CommandBindings.Add(new CommandBinding(Komande.Novo, (sender, e) => NoviEntitet()));
        CommandBindings.Add(new CommandBinding(Komande.Izmeni, (sender, e) => IzmeniEntitet(),
            (sender, e) => e.CanExecute = IzabraniEntitet() != null));
        CommandBindings.Add(new CommandBinding(Komande.Obrisi, (sender, e) => ObrisiEntitet(),
            (sender, e) => e.CanExecute = IzabraniEntitet() != null));
        CommandBindings.Add(new CommandBinding(Komande.Pretrazi, (sender, e) => Pretrazi()));

        CommandBindings.Add(new CommandBinding(Komande.Sacuvaj, (sender, e) => Sacuvaj()));
        CommandBindings.Add(new CommandBinding(Komande.OtvoriPosetioce, (sender, e) => tcEntiteti.SelectedItem = tabPosetioci));
        CommandBindings.Add(new CommandBinding(Komande.OtvoriAutore, (sender, e) => tcEntiteti.SelectedItem = tabAutori));
        CommandBindings.Add(new CommandBinding(Komande.OtvoriKnjige, (sender, e) => tcEntiteti.SelectedItem = tabKnjige));
        CommandBindings.Add(new CommandBinding(Komande.OtvoriIzdavace, (sender, e) => OtvoriIzdavace()));
        CommandBindings.Add(new CommandBinding(Komande.Zatvori, (sender, e) => Close()));
        CommandBindings.Add(new CommandBinding(Komande.OProgramu, (sender, e) => PrikaziOProgramu()));
    }


    private void Sacuvaj()
    {
        _kontroleri.SacuvajSve();
        MessageBox.Show(this, "Trenutno stanje aplikacije je sačuvano.", "Save",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OtvoriIzdavace()
    {
        IzdavaciProzor prozor = new IzdavaciProzor(_kontroleri.Izdavaci) { Owner = this };
        prozor.ShowDialog();
    }

    private void PrikaziOProgramu()
    {
        string tekst =
            "Sajam knjiga, verzija 3.0" + Environment.NewLine +
            "Informacioni sistem uprave sajma knjiga - desktop aplikacija za referenta sajma " +
            "za evidenciju posetilaca, autora, knjiga, izdavača i kupovina." + Environment.NewLine +
            Environment.NewLine +
            "Autori:" + Environment.NewLine +
            "Danica Djokic - studentkinja Fakulteta tehničkih nauka u Novom Sadu. Radila posetioce, " +
            "kupovine, izdavače, meni i statusnu traku." + Environment.NewLine +
            "Andrijana Cvrkota - studentkinja Fakulteta tehničkih nauka u Novom Sadu. Radila autore, " +
            "knjige, adrese, glavni prozor i traku sa alatkama.";
        MessageBox.Show(this, tekst, "About", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private Tab AktivniTab()
    {
        if (tcEntiteti.SelectedItem == tabAutori)
        {
            return Tab.Autori;
        }
        if (tcEntiteti.SelectedItem == tabKnjige)
        {
            return Tab.Knjige;
        }
        return Tab.Posetioci;
    }

    private object? IzabraniEntitet()
    {
        switch (AktivniTab())
        {
            case Tab.Autori: return IzabraniAutor;
            case Tab.Knjige: return IzabranaKnjiga;
            default: return IzabraniPosetilac;
        }
    }

    
    private void NoviEntitet()
    {
        switch (AktivniTab())
        {
            case Tab.Posetioci:
                new PosetilacDialog(_kontroleri.Posetioci) { Owner = this }.ShowDialog();
                break;
            case Tab.Autori:
                new AutorDialog(_kontroleri.Autori) { Owner = this }.ShowDialog();
                break;
            case Tab.Knjige:
                new KnjigaDialog(_kontroleri.Knjige, _kontroleri.Autori) { Owner = this }.ShowDialog();
                break;
        }
    }

    
    private void IzmeniEntitet()
    {
        switch (AktivniTab())
        {
            case Tab.Posetioci:
                Posetilac? posetilac = IzabraniPosetilac != null ? _kontroleri.Posetioci.GetById(IzabraniPosetilac.Id) : null;
                if (posetilac != null)
                {
                    new PosetilacDialog(_kontroleri.Posetioci, posetilac) { Owner = this }.ShowDialog();
                }
                break;
            case Tab.Autori:
                Autor? autor = IzabraniAutor != null ? _kontroleri.Autori.GetById(IzabraniAutor.Id) : null;
                if (autor != null)
                {
                    new AutorDialog(_kontroleri.Autori, autor) { Owner = this }.ShowDialog();
                }
                break;
            case Tab.Knjige:
                Knjiga? knjiga = IzabranaKnjiga != null ? _kontroleri.Knjige.GetById(IzabranaKnjiga.Id) : null;
                if (knjiga != null)
                {
                    new KnjigaDialog(_kontroleri.Knjige, _kontroleri.Autori, knjiga) { Owner = this }.ShowDialog();
                }
                break;
        }
    }

    
    private void ObrisiEntitet()
    {
        switch (AktivniTab())
        {
            case Tab.Posetioci:
                ObrisiPosetioca();
                break;
            case Tab.Autori:
                ObrisiAutora();
                break;
            case Tab.Knjige:
                ObrisiKnjigu();
                break;
        }
    }

    private void ObrisiPosetioca()
    {
        if (IzabraniPosetilac == null)
        {
            return;
        }
        int id = IzabraniPosetilac.Id;
        string sta = $"posetioca {IzabraniPosetilac.Ime} {IzabraniPosetilac.Prezime}";
        if (PotvrdiBrisanje(sta, _kontroleri.Posetioci.GetPosledicaBrisanja(id), "Brisanje posetioca"))
        {
            Izvrsi(() => _kontroleri.Posetioci.Obrisi(id));
        }
    }

    private void ObrisiAutora()
    {
        if (IzabraniAutor == null)
        {
            return;
        }
        int id = IzabraniAutor.Id;
        if (PotvrdiBrisanje($"autora {IzabraniAutor.ImePrezime}", _kontroleri.Autori.GetPosledicaBrisanja(id), "Brisanje autora"))
        {
            Izvrsi(() => _kontroleri.Autori.Obrisi(id));
        }
    }

    private void ObrisiKnjigu()
    {
        if (IzabranaKnjiga == null)
        {
            return;
        }
        int id = IzabranaKnjiga.Id;
        if (PotvrdiBrisanje($"knjigu \"{IzabranaKnjiga.Naziv}\"", _kontroleri.Knjige.GetPosledicaBrisanja(id), "Brisanje knjige"))
        {
            Izvrsi(() => _kontroleri.Knjige.Obrisi(id));
        }
    }

    
    private bool PotvrdiBrisanje(string sta, List<string> posledice, string naslov)
    {
        string poruka = $"Da li ste sigurni da želite da obrišete {sta}?";
        if (posledice.Count > 0)
        {
            poruka += Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, posledice);
        }
        return MessageBox.Show(this, poruka, naslov, MessageBoxButton.YesNo,
            MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
    }

    private void Izvrsi(Action akcija)
    {
        try
        {
            akcija();
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Pretrazi()
    {
        string upit = tbPretraga.Text.Trim();
        switch (AktivniTab())
        {
            case Tab.Posetioci:
                _upitPosetilaca = upit;
                _stranePosetilaca.PrvaStrana();
                OsveziPosetioce();
                if (Posetioci.Count == 0 && upit.Length > 0)
                {
                    MessageBox.Show(this, "Nijedan posetilac ne odgovara upitu." + Environment.NewLine +
                        "Upit: prezime / prezime, ime / broj članske karte, ime, prezime.",
                        "Pretraga", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                break;
            case Tab.Autori:
                _upitAutora = upit;
                _straneAutora.PrvaStrana();
                OsveziAutore();
                if (Autori.Count == 0 && upit.Length > 0)
                {
                    MessageBox.Show(this, "Nijedan autor ne odgovara upitu." + Environment.NewLine +
                        "Upit: prezime / prezime, ime.",
                        "Pretraga", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                break;
            case Tab.Knjige:
                _upitKnjiga = upit;
                _straneKnjiga.PrvaStrana();
                OsveziKnjige();
                if (Knjige.Count == 0 && upit.Length > 0)
                {
                    MessageBox.Show(this, "Nijedna knjiga ne odgovara upitu." + Environment.NewLine +
                        "Upit: deo naziva ili deo ISBN broja.",
                        "Pretraga", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                break;
        }
    }

    private string UpitAktivnogTaba()
    {
        switch (AktivniTab())
        {
            case Tab.Autori: return _upitAutora;
            case Tab.Knjige: return _upitKnjiga;
            default: return _upitPosetilaca;
        }
    }

    private void Pretraga_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            Pretrazi();
            e.Handled = true;
        }
    }


    private void PodesiStatusnuTraku()
    {
        OsveziVremeIDatum();

        _sat.Interval = TimeSpan.FromSeconds(1);
        _sat.Tick += (sender, e) => OsveziVremeIDatum();
        _sat.Start();

        tcEntiteti.SelectionChanged += TabPromenjen;
        OsveziNazivTaba();
    }

    private void OsveziVremeIDatum()
    {
        DateTime sada = DateTime.Now;
        tbVreme.Text = sada.ToString("HH:mm:ss");
        tbDatum.Text = sada.ToString("dd.MM.yyyy.");
    }

    private void TabPromenjen(object sender, SelectionChangedEventArgs e)
    {
        
        if (!ReferenceEquals(e.Source, tcEntiteti))
        {
            return;
        }
        OsveziNazivTaba();
        tbPretraga.Text = UpitAktivnogTaba();
    }

    private void OsveziNazivTaba()
    {
        if (tcEntiteti.SelectedItem is TabItem tab)
        {
            sbiTab.Content = tab.Header;
        }
    }
}
