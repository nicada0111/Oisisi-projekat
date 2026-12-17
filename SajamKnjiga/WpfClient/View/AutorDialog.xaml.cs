using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;
namespace SajamKnjiga.WpfClient.View;

public partial class AutorDialog : Window
{
    private readonly AutorController _autorController;

    public AutorDTO Autor { get; }

    public AutorDialog(AutorController autorController)
    {
        InitializeComponent();
        _autorController = autorController;
        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;
        Autor = new AutorDTO();
        Autor.JeBrojLicneKarteZauzet = broj => _autorController.JeBrojLicneKarteZauzet(broj, Autor.Id);
        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Autor.IsValid)
        {
            return;
        }
        try
        {
            _autorController.Dodaj(Autor.ToAutor(), Autor.ToAdresa());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
           MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
