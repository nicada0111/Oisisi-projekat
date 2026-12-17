using System.Collections.ObjectModel;
using System.Windows;
using SajamKnjiga.Core.Controller;
using SajamKnjiga.Core.Models;
using SajamKnjiga.Core.Observer;
using SajamKnjiga.Core.Utils;
using SajamKnjiga.WpfClient.DTO;

namespace SajamKnjiga.WpfClient.View;


public partial class IzdavaciProzor : Window, IObserver
{
    private readonly IzdavacController _izdavacController;

    public ObservableCollection<IzdavacDTO> Izdavaci { get; } = new ObservableCollection<IzdavacDTO>();
    public IzdavacDTO? IzabraniIzdavac { get; set; }

    public IzdavaciProzor(IzdavacController izdavacController)
    {
        InitializeComponent();
        DataContext = this;
        _izdavacController = izdavacController;

        _izdavacController.Subscribe(this);
        Closed += (sender, e) => _izdavacController.Unsubscribe(this);
        Update();
    }

    public void Update()
    {
        Izdavaci.Clear();
        foreach (Izdavac izdavac in _izdavacController.GetAll())
        {
            Izdavaci.Add(new IzdavacDTO(izdavac));
        }
    }

    private void Dodaj_Click(object sender, RoutedEventArgs e)
    {
        IzdavacDialog dijalog = new IzdavacDialog(_izdavacController) { Owner = this };
        dijalog.ShowDialog();
    }

    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
        if (IzabraniIzdavac == null)
        {
            MessageBox.Show(this, "Izaberite izdavača za izmenu.", "Izdavači");
            return;
        }
        Izdavac? izdavac = _izdavacController.GetById(IzabraniIzdavac.Id);
        if (izdavac != null)
        {
            IzdavacDialog dijalog = new IzdavacDialog(_izdavacController, izdavac) { Owner = this };
            dijalog.ShowDialog();
        }
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
        if (IzabraniIzdavac == null)
        {
            MessageBox.Show(this, "Izaberite izdavača za brisanje.", "Izdavači");
            return;
        }

        string poruka = $"Da li ste sigurni da želite da obrišete izdavača \"{IzabraniIzdavac.Naziv}\"?";
        List<string> posledice = _izdavacController.GetPosledicaBrisanja(IzabraniIzdavac.Id);
        if (posledice.Count > 0)
        {
            poruka += Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, posledice);
        }
        if (MessageBox.Show(this, poruka, "Brisanje izdavača", MessageBoxButton.YesNo,
                MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            _izdavacController.Obrisi(IzabraniIzdavac.Id);
        }
        catch (ValidacijaException ex)
        {
            MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
