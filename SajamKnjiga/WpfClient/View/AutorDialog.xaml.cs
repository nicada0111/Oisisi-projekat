using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;
namespace SajamKnjiga.WpfClient.View;

public partial class AutorDialog : Window
{
    private readonly AutorController _autorController;
    private readonly bool _izmena;

    public AutorDTO Autor { get; }

    public ObservableCollection<KnjigaDTO> Knjige { get; } = new ObservableCollection<KnjigaDTO>();

    public AutorDialog(AutorController autorController, Autor? postojeci = null)
    {
        InitializeComponent();
        _autorController = autorController;
        _izmena = postojeci != null;
        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;
        Autor = postojeci != null ? new AutorDTO(postojeci) : new AutorDTO();
        if (_izmena)
        {
            Title = "Izmena autora";
            OsveziKnjige();
        }
        else
        {
            tabKnjige.Visibility = Visibility.Collapsed;
        }
        Autor.JeBrojLicneKarteZauzet = broj => _autorController.JeBrojLicneKarteZauzet(broj, Autor.Id);
        DataContext = this;
    }

    private void OsveziKnjige()
    {
        Autor? autor = _autorController.GetById(Autor.Id);
        Knjige.Clear();
        if (autor == null)
        {
            return;
        }
        foreach (Knjiga knjiga in autor.Knjige)
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
    }

    private void DodajKnjigu_Click(object sender, RoutedEventArgs e)
    {
        List<Knjiga> knjige = _autorController.GetKnjigeKojeNisuAutorove(Autor.Id);
        if (knjige.Count == 0)
        {
            MessageBox.Show(this, "Nema knjiga koje se mogu dodati ovom autoru.", "Dodaj knjigu",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        IzborKnjigeDialog dijalog = new IzborKnjigeDialog("Dodaj knjigu",
            $"Izaberite knjigu koju želite da dodate autoru {Autor.Ime} {Autor.Prezime}.", "Potvrdi", knjige)
        {
            Owner = this
        };
        if (dijalog.ShowDialog() != true || dijalog.IzabranaKnjigaId == null)
        {
            return;
        }
        int knjigaId = dijalog.IzabranaKnjigaId.Value;
        Izvrsi(() => _autorController.DodajKnjigu(Autor.Id, knjigaId));
    }

    private void Knjige_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnUkloniKnjigu.IsEnabled = dgKnjige.SelectedItem != null;
    }

    private void UkloniKnjigu_Click(object sender, RoutedEventArgs e)
    {
        if (dgKnjige.SelectedItem is not KnjigaDTO knjiga)
        {
            return;
        }
        string poruka = $"Da li želite da uklonite knjigu \"{knjiga.Naziv}\" iz spiska knjiga autora {Autor.Ime} {Autor.Prezime}?";
        if (knjiga.AutoriIds.Count == 1)
        {
            poruka += Environment.NewLine + "Knjiga će ostati bez autora.";
        }
        if (!PotvrdaDialog.Pitaj(this, "Uklanjanje knjige", poruka))
        {
            return;
        }
        Izvrsi(() => _autorController.UkloniKnjigu(Autor.Id, knjiga.Id));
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
        OsveziKnjige();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Autor.IsValid)
        {
            return;
        }
        try
        {
            if (_izmena)
            {
                _autorController.Izmeni(Autor.ToAutor(), Autor.ToAdresa());
            }
            else
            {
                _autorController.Dodaj(Autor.ToAutor(), Autor.ToAdresa());
            }
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
