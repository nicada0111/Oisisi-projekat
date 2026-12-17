using System.Windows;
using SajamKnjiga.Core.DAO;
using SajamKnjiga.WpfClient.View;

namespace SajamKnjiga.WpfClient;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Kontroleri kontroleri;
        try
        {
            kontroleri = new Kontroleri(new DataContext());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Greška pri učitavanju podataka: " + ex.Message, "Sajam knjiga",
                MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
            return;
        }

        GlavniProzor glavniProzor = new GlavniProzor(kontroleri);
        MainWindow = glavniProzor;
        glavniProzor.Show();
    }
}
