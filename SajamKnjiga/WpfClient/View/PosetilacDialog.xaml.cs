using System.Collections.ObjectModel;
using System.Globalization;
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

    public ObservableCollection<KupovinaDTO> Kupljene { get; } = new ObservableCollection<KupovinaDTO>();

    public ObservableCollection<KnjigaDTO> Zelje { get; } = new ObservableCollection<KnjigaDTO>();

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
            OsveziListe();
        }
        else
        {
            tabKupljene.Visibility = Visibility.Collapsed;
            tabZelje.Visibility = Visibility.Collapsed;
        }
        Posetilac.JeBrojClanskeKarteZauzet = broj => _posetilacController.JeBrojClanskeKarteZauzet(broj, Posetilac.Id);

        DataContext = this;
    }

    private void OsveziListe()
    {
        Posetilac? posetilac = _posetilacController.GetById(Posetilac.Id);
        if (posetilac == null)
        {
            return;
        }

        Kupljene.Clear();
        foreach (Kupovina kupovina in posetilac.Kupovine)
        {
            Kupljene.Add(new KupovinaDTO(kupovina));
        }

        Zelje.Clear();
        foreach (Knjiga knjiga in posetilac.ListaZelja)
        {
            Zelje.Add(new KnjigaDTO(knjiga));
        }

        Posetilac.ListaZeljaIds = new List<int>(posetilac.ListaZeljaIds);

        tbProsecnaOcena.Text = "Prosečna ocena: " + posetilac.ProsecnaOcena.ToString("0.00", CultureInfo.InvariantCulture);
        tbUkupnaPotrosnja.Text = "Ukupna potrošnja: " + posetilac.UkupnaPotrosnja.ToString("0.00", CultureInfo.InvariantCulture) + " din";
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
