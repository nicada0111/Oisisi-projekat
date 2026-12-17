using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;


public partial class PosetilacDialog : Window
{
    private readonly PosetilacController _posetilacController;

    public PosetilacDTO Posetilac { get; }

    public List<string> Statusi { get; } = new List<string> { PosetilacDTO.StatusRedovan, PosetilacDTO.StatusVip };

    public PosetilacDialog(PosetilacController posetilacController)
    {
        InitializeComponent();
        _posetilacController = posetilacController;

        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;

        Posetilac = new PosetilacDTO();
        Posetilac.JeBrojClanskeKarteZauzet = broj => _posetilacController.JeBrojClanskeKarteZauzet(broj, Posetilac.Id);

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Posetilac.IsValid)
        {
            return;
        }
        try
        {
            _posetilacController.Dodaj(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
