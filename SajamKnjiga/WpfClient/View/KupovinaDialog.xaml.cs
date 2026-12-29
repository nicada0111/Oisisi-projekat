using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;

public partial class KupovinaDialog : Window
{
    private readonly PosetilacController _posetilacController;

    public UpisKupovineDTO Kupovina { get; }

    public KupovinaDialog(PosetilacController posetilacController, int posetilacId, KnjigaDTO knjiga)
    {
        InitializeComponent();
        _posetilacController = posetilacController;
        Kupovina = new UpisKupovineDTO(posetilacId, knjiga);
        dpDatumKupovine.DisplayDateEnd = DateTime.Today;
        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Kupovina.IsValid)
        {
            return;
        }
        try
        {
            _posetilacController.UpisiKupovinu(Kupovina.ToKupovina());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
