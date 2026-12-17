using System.Windows.Input;
namespace SajamKnjiga.WpfClient;

public static class Komande
{
    public static readonly RoutedUICommand Novo = Napravi("Novo", nameof(Novo), Key.N, ModifierKeys.Control);
    public static readonly RoutedUICommand Izmeni = Napravi("Izmeni", nameof(Izmeni), Key.E, ModifierKeys.Control);
    public static readonly RoutedUICommand Obrisi = Napravi("Obriši", nameof(Obrisi), Key.D, ModifierKeys.Control);
    public static readonly RoutedUICommand Pretrazi = Napravi("Pretraži", nameof(Pretrazi), Key.F, ModifierKeys.Control);

    private static RoutedUICommand Napravi(string tekst, string naziv, Key taster, ModifierKeys modifikator)
    {
        InputGestureCollection precice = new InputGestureCollection();
        precice.Add(new KeyGesture(taster, modifikator));
        return new RoutedUICommand(tekst, naziv, typeof(Komande), precice);
    }
}
