using System.Windows;

namespace SajamKnjiga.WpfClient.View;

public partial class PotvrdaDialog : Window
{
    public PotvrdaDialog(string naslov, string poruka)
    {
        InitializeComponent();
        Title = naslov;
        tbPoruka.Text = poruka;
    }

    public static bool Pitaj(Window vlasnik, string naslov, string poruka)
    {
        PotvrdaDialog dijalog = new PotvrdaDialog(naslov, poruka) { Owner = vlasnik };
        return dijalog.ShowDialog() == true;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }
}
