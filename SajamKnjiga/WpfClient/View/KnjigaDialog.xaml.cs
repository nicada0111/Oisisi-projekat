using System.Windows;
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
        }
        Knjiga.JeIsbnZauzet = isbn => _knjigaController.JeIsbnZauzet(isbn, Knjiga.Id);
        OsveziAutora();

        
        DataContext = this;
    }

    private void OsveziAutora()
    {
        bool imaAutora = Knjiga.AutoriIds.Count > 0;
        btnDodajAutora.IsEnabled = !imaAutora;
        btnUkloniAutora.IsEnabled = imaAutora;
    }

    private void DodajAutora_Click(object sender, RoutedEventArgs e)
    {
        IzborAutoraDialog dijalog = new IzborAutoraDialog(Autori) { Owner = this };
        if (dijalog.ShowDialog() != true || dijalog.IzabraniAutor == null)
        {
            return;
        }
        AutorDTO autor = dijalog.IzabraniAutor;
        Knjiga.PostaviAutore(new List<int> { autor.Id }, autor.ImePrezime);
        OsveziAutora();
    }

    private void UkloniAutora_Click(object sender, RoutedEventArgs e)
    {
        if (Knjiga.AutoriIds.Count == 0)
        {
            return;
        }
        string poruka = $"Da li želite da uklonite autora {Knjiga.AutoriTekst} sa knjige?";
        if (!PotvrdaDialog.Pitaj(this, "Uklanjanje autora sa knjige", poruka))
        {
            return;
        }
        Knjiga.PostaviAutore(new List<int>(), string.Empty);
        OsveziAutora();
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
