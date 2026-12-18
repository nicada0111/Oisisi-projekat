using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;


public partial class PosetilacDialog : Window
{
    private readonly PosetilacController _posetilacController;
    private readonly bool _izmena;

    public PosetilacDTO Posetilac { get; }

    public List<string> Statusi { get; } = new List<string> { PosetilacDTO.StatusRedovan, PosetilacDTO.StatusVip };

    public List<KupovinaDTO> Kupljene { get; } = new List<KupovinaDTO>();

    public List<KnjigaDTO> Zelje { get; } = new List<KnjigaDTO>();

    public PosetilacDialog(PosetilacController posetilacController, Posetilac? postojeci = null)
    {
        InitializeComponent();
        _posetilacController = posetilacController;
        _izmena = postojeci != null;

        dpDatumRodjenja.DisplayDateEnd = DateTime.Today;

        Posetilac = postojeci != null ? new PosetilacDTO(postojeci) : new PosetilacDTO();
        if (postojeci != null)
        {
            Title = "Izmena posetioca";
            foreach (Kupovina kupovina in postojeci.Kupovine)
            {
                Kupljene.Add(new KupovinaDTO(kupovina));
            }
            foreach (Knjiga knjiga in postojeci.ListaZelja)
            {
                Zelje.Add(new KnjigaDTO(knjiga));
            }
        }
        else
        {
            tabKupljene.Visibility = Visibility.Collapsed;
            tabZelje.Visibility = Visibility.Collapsed;
        }
        Posetilac.JeBrojClanskeKarteZauzet = broj => _posetilacController.JeBrojClanskeKarteZauzet(broj, Posetilac.Id);

        DataContext = this;
    }

    private void Potvrdi_Click(object sender, RoutedEventArgs e)
    {
        if (!Posetilac.IsValid)
        {
            return;
        }
        try
        {
            if (_izmena)
            {
                _posetilacController.Izmeni(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
            }
            else
            {
                _posetilacController.Dodaj(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
            }
            DialogResult = true;
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
