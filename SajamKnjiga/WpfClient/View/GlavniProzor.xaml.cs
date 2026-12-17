using System.Windows;

namespace SajamKnjiga.WpfClient.View;

public partial class GlavniProzor : Window
{
    private readonly Kontroleri _kontroleri;

    public GlavniProzor(Kontroleri kontroleri)
    {
        InitializeComponent();
        _kontroleri = kontroleri;

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Closing += (sender, e) => _kontroleri.SacuvajSve();
    }
}
