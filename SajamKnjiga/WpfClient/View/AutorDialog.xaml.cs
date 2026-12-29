using System.Collections.ObjectModel;
using System.Windows;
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
