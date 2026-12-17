using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace SajamKnjiga.WpfClient.View;


public partial class GlavniProzor : Window
{
    private readonly Kontroleri _kontroleri;
    private readonly DispatcherTimer _sat = new DispatcherTimer();

    public GlavniProzor(Kontroleri kontroleri)
    {
        InitializeComponent();
        _kontroleri = kontroleri;

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;

        PodesiStatusnuTraku();

        
        Closing += (sender, e) => _kontroleri.SacuvajSve();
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
