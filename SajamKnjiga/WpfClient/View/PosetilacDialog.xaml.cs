using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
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

    private void Kupljene_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnPonistiKupovinu.IsEnabled = dgKupljene.SelectedItem != null;
    }

    private void PonistiKupovinu_Click(object sender, RoutedEventArgs e)
    {
        if (dgKupljene.SelectedItem is not KupovinaDTO kupovina)
        {
            return;
        }
        string poruka = $"Da li želite da poništite kupovinu knjige \"{kupovina.NazivKnjige}\"?" + Environment.NewLine +
                        "Knjiga će biti prebačena na listu želja posetioca.";
        if (!PotvrdaDialog.Pitaj(this, "Poništavanje kupovine", poruka))
        {
            return;
        }
        Izvrsi(() => _posetilacController.PonistiKupovinu(kupovina.Id));
    }

    private void DodajZelju_Click(object sender, RoutedEventArgs e)
    {
        List<Knjiga> knjige = _posetilacController.GetKnjigeZaListuZelja(Posetilac.Id);
        if (knjige.Count == 0)
        {
            MessageBox.Show(this, "Nema knjiga koje se mogu dodati na listu želja ovog posetioca.", "Lista želja",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        IzborKnjigeDialog dijalog = new IzborKnjigeDialog("Dodavanje knjige na listu želja",
            $"Izaberite knjigu koju posetilac {Posetilac.Ime} {Posetilac.Prezime} želi da doda na listu želja.",
            "Dodaj", knjige) { Owner = this };
        if (dijalog.ShowDialog() != true || dijalog.IzabranaKnjigaId == null)
        {
            return;
        }
        int knjigaId = dijalog.IzabranaKnjigaId.Value;
        Izvrsi(() => _posetilacController.DodajNaListuZelja(Posetilac.Id, knjigaId));
    }

    private void Zelje_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        btnObrisiZelju.IsEnabled = dgZelje.SelectedItem != null;
        btnKupovina.IsEnabled = dgZelje.SelectedItem != null;
    }

    private void ObrisiZelju_Click(object sender, RoutedEventArgs e)
    {
        if (dgZelje.SelectedItem is not KnjigaDTO knjiga)
        {
            return;
        }
        string poruka = $"Da li želite da uklonite knjigu \"{knjiga.Naziv}\" sa liste želja posetioca?";
        if (!PotvrdaDialog.Pitaj(this, "Uklanjanje knjige sa liste želja", poruka))
        {
            return;
        }
        Izvrsi(() => _posetilacController.UkloniSaListeZelja(Posetilac.Id, knjiga.Id));
    }

    private void Kupovina_Click(object sender, RoutedEventArgs e)
    {
        if (dgZelje.SelectedItem is not KnjigaDTO knjiga)
        {
            return;
        }
        KupovinaDialog dijalog = new KupovinaDialog(_posetilacController, Posetilac.Id, knjiga) { Owner = this };
        if (dijalog.ShowDialog() == true)
        {
            OsveziListe();
            tcPosetilac.SelectedItem = tabKupljene;
        }
    }

    private void Izvrsi(Action akcija)
    {
        try
        {
            akcija();
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        OsveziListe();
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
