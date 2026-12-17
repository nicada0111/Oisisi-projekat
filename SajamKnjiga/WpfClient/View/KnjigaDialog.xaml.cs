using System.Windows;
using System.Windows.Controls;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;


public partial class KnjigaDialog : Window
{
    private readonly KnjigaController _knjigaController;

    public KnjigaDTO Knjiga { get; }

    public List<AutorDTO> Autori { get; } = new List<AutorDTO>();

    public List<IzdavacDTO> Izdavaci { get; } = new List<IzdavacDTO>();

    public KnjigaDialog(KnjigaController knjigaController, AutorController autorController)
    {
        InitializeComponent();
        _knjigaController = knjigaController;

        foreach (Autor autor in autorController.GetAll())
        {
            Autori.Add(new AutorDTO(autor));
        }
        Izdavaci.Add(new IzdavacDTO { Id = 0, Naziv = "(bez izdavača)" });
        foreach (Izdavac izdavac in _knjigaController.GetIzdavaci())
        {
            Izdavaci.Add(new IzdavacDTO(izdavac));
        }

        Knjiga = new KnjigaDTO();
        Knjiga.JeIsbnZauzet = isbn => _knjigaController.JeIsbnZauzet(isbn, Knjiga.Id);

        DataContext = this;
    }

    private void AutoriPromenjeni(object sender, SelectionChangedEventArgs e)
    {
        Knjiga.AutoriIds = lbAutori.SelectedItems.Cast<AutorDTO>().Select(a => a.Id).ToList();
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Knjiga.IsValid)
        {
            return;
        }
        try
        {
            _knjigaController.Dodaj(Knjiga.ToKnjiga());
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
