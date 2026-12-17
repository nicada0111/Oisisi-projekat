using System.Windows.Input;

namespace SajamKnjiga.WpfClient;


public static class Komande
{
    public static readonly RoutedUICommand Novo = Napravi("Novo", nameof(Novo), Key.N, ModifierKeys.Control);
    public static readonly RoutedUICommand Izmeni = Napravi("Izmeni", nameof(Izmeni), Key.E, ModifierKeys.Control);
    public static readonly RoutedUICommand Obrisi = Napravi("Obriši", nameof(Obrisi), Key.D, ModifierKeys.Control);
    public static readonly RoutedUICommand Pretrazi = Napravi("Pretraži", nameof(Pretrazi), Key.F, ModifierKeys.Control);

    public static readonly RoutedUICommand Sacuvaj = Napravi("Save", nameof(Sacuvaj), Key.S, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriPosetioce = Napravi("Posetioci", nameof(OtvoriPosetioce), Key.D1, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriAutore = Napravi("Autori", nameof(OtvoriAutore), Key.D2, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriKnjige = Napravi("Knjige", nameof(OtvoriKnjige), Key.D3, ModifierKeys.Control);
    public static readonly RoutedUICommand OtvoriIzdavace = Napravi("Izdavači", nameof(OtvoriIzdavace), Key.I, ModifierKeys.Control);
    public static readonly RoutedUICommand Zatvori = Napravi("Close", nameof(Zatvori), Key.Q, ModifierKeys.Control);
    public static readonly RoutedUICommand OProgramu = Napravi("About", nameof(OProgramu), Key.F1, ModifierKeys.None);

    private static RoutedUICommand Napravi(string tekst, string naziv, Key taster, ModifierKeys modifikator)
    {
        InputGestureCollection precice = new InputGestureCollection();
        precice.Add(new KeyGesture(taster, modifikator));
        return new RoutedUICommand(tekst, naziv, typeof(Komande), precice);
    }
}
