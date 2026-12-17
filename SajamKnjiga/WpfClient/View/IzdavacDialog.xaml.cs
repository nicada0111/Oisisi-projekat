using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;


public partial class IzdavacDialog : Window
{
    private readonly IzdavacController _izdavacController;
    private readonly bool _izmena;

    public IzdavacDTO Izdavac { get; }

    public List<AutorDTO> MoguciSefovi { get; } = new List<AutorDTO>();

    public IzdavacDialog(IzdavacController izdavacController, Izdavac? postojeci = null)
    {
        InitializeComponent();
        _izdavacController = izdavacController;
        _izmena = postojeci != null;

        MoguciSefovi.Add(new AutorDTO { Id = 0, Ime = "(bez šefa)" });
        foreach (Autor autor in _izdavacController.GetMoguciSefovi())
        {
            MoguciSefovi.Add(new AutorDTO(autor));
        }

        Izdavac = postojeci != null ? new IzdavacDTO(postojeci) : new IzdavacDTO();
        Izdavac.JeSifraZauzeta = sifra => _izdavacController.JeSifraZauzeta(sifra, Izdavac.Id);
        if (_izmena)
        {
            Title = "Izmena izdavača";
        }

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Izdavac.IsValid)
        {
            return;
        }
        try
        {
            if (_izmena)
            {
                _izdavacController.Izmeni(Izdavac.ToIzdavac());
            }
            else
            {
                _izdavacController.Dodaj(Izdavac.ToIzdavac());
            }
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
