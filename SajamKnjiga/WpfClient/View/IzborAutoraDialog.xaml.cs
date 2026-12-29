using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;

public partial class IzborAutoraDialog : Window
{
    public List<AutorDTO> Autori { get; }

    public AutorDTO? IzabraniAutor { get; private set; }

    public IzborAutoraDialog(List<AutorDTO> autori)
    {
        InitializeComponent();
        Autori = autori;
        DataContext = this;
    }

    private void Autori_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnPotvrdi.IsEnabled = dgAutori.SelectedItem != null;
    }

    private void Autori_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        Potvrdi();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        Potvrdi();
    }

    private void Potvrdi()
    {
        if (dgAutori.SelectedItem is not AutorDTO autor)
        {
            return;
        }
        IzabraniAutor = autor;
        DialogResult = true;
    }
}
