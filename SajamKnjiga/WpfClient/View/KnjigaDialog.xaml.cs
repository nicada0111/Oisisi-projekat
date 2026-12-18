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
    private readonly bool _izmena;

    public KnjigaDTO Knjiga { get; }

    public List<AutorDTO> Autori { get; } = new List<AutorDTO>();

    public List<IzdavacDTO> Izdavaci { get; } = new List<IzdavacDTO>();

    public KnjigaDialog(KnjigaController knjigaController, AutorController autorController, Knjiga? postojeca = null)
    {
        InitializeComponent();
        _knjigaController = knjigaController;
        _izmena = postojeca != null;

        foreach (Autor autor in autorController.GetAll())
        {
            Autori.Add(new AutorDTO(autor));
        }
        Izdavaci.Add(new IzdavacDTO { Id = 0, Naziv = "(bez izdavača)" });
        foreach (Izdavac izdavac in _knjigaController.GetIzdavaci())
        {
            Izdavaci.Add(new IzdavacDTO(izdavac));
        }

        
        Knjiga = postojeca != null ? new KnjigaDTO(postojeca) : new KnjigaDTO();
        if (_izmena)
        {
            Title = "Izmena knjige";
           
            Loaded += (sender, e) => OznaciAutoreKnjige();
        }
        Knjiga.JeIsbnZauzet = isbn => _knjigaController.JeIsbnZauzet(isbn, Knjiga.Id);

        
        DataContext = this;
    }

    private void OznaciAutoreKnjige()
    {
        List<int> autoriKnjige = new List<int>(Knjiga.AutoriIds);
        foreach (AutorDTO autor in Autori.Where(a => autoriKnjige.Contains(a.Id)))
        {
            lbAutori.SelectedItems.Add(autor);
        }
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
            if (_izmena)
            {
                _knjigaController.Izmeni(Knjiga.ToKnjiga());
            }
            else
            {
                _knjigaController.Dodaj(Knjiga.ToKnjiga());
            }
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
