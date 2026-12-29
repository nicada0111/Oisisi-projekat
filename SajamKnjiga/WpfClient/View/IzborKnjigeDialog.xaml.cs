using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SajamKnjiga.Core.Models;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;

public partial class IzborKnjigeDialog : Window
{
    public List<KnjigaDTO> Knjige { get; } = new List<KnjigaDTO>();

    public int? IzabranaKnjigaId { get; private set; }

    public IzborKnjigeDialog(string naslov, string opis, string tekstPotvrde, IEnumerable<Knjiga> knjige)
    {
        InitializeComponent();
        Title = naslov;
        tbOpis.Text = opis;
        btnPotvrdi.Content = tekstPotvrde;
        foreach (Knjiga knjiga in knjige)
        {
            Knjige.Add(new KnjigaDTO(knjiga));
        }
        DataContext = this;
    }

    private void Knjige_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnPotvrdi.IsEnabled = dgKnjige.SelectedItem != null;
    }

    private void Knjige_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        Potvrdi();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        Potvrdi();
    }

    private void Potvrdi()
    {
        if (dgKnjige.SelectedItem is not KnjigaDTO knjiga)
        {
            return;
        }
        IzabranaKnjigaId = knjiga.Id;
        DialogResult = true;
    }
}
