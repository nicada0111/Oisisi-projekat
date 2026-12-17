using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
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
        Posetioci.Clear();
        foreach (Posetilac posetilac in _kontroleri.Posetioci.GetAll())
        {
            Posetioci.Add(new PosetilacDTO(posetilac));
        }

        Autori.Clear();
        foreach (Autor autor in _kontroleri.Autori.GetAll())
        {
            Autori.Add(new AutorDTO(autor));
        }

        Knjige.Clear();
        foreach (Knjiga knjiga in _kontroleri.Knjige.GetAll())
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
    }


    private void PodesiKomande()
    {
        
        CommandBindings.Add(new CommandBinding(Komande.Novo, (sender, e) => NoviEntitet()));
        CommandBindings.Add(new CommandBinding(Komande.Izmeni, (sender, e) => IzmeniEntitet(),
            (sender, e) => e.CanExecute = IzabraniEntitet() != null));
        CommandBindings.Add(new CommandBinding(Komande.Obrisi, (sender, e) => ObrisiEntitet(),
            (sender, e) => e.CanExecute = IzabraniEntitet() != null));
        CommandBindings.Add(new CommandBinding(Komande.Pretrazi, (sender, e) => Pretrazi()));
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
            default:
                PrikaziNijeImplementirano();
                break;
        }
    }

    private void IzmeniEntitet()
    {
        switch (AktivniTab())
        {
            default:
                PrikaziNijeImplementirano();
                break;
        }
    }

    private void ObrisiEntitet()
    {
        switch (AktivniTab())
        {
            default:
                PrikaziNijeImplementirano();
                break;
        }
    }

    private void Pretrazi()
    {
        
        MessageBox.Show(this, "Pretraga entiteta biće dostupna u narednoj fazi projekta (8.19).",
            "Pretraga", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void PrikaziNijeImplementirano()
    {
        MessageBox.Show(this, "Ova funkcionalnost za izabrani tab još nije implementirana.",
            "Sajam knjiga", MessageBoxButton.OK, MessageBoxImage.Information);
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
    }

    private void OsveziNazivTaba()
    {
        if (tcEntiteti.SelectedItem is TabItem tab)
        {
            sbiTab.Content = tab.Header;
        }
    }
}
