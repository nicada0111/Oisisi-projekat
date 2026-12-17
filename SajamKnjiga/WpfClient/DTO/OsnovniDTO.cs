using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
namespace SajamKnjiga.WpfClient.DTO;

public abstract class OsnovniDTO : INotifyPropertyChanged, IDataErrorInfo
{
    public const string PorukaObavezno = "Polje je obavezno.";
    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string naziv)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(naziv));
    }
    protected void Postavi<T>(ref T polje, T vrednost, [CallerMemberName] string naziv = "")
    {
        if (EqualityComparer<T>.Default.Equals(polje, vrednost))
        {
            return;
        }
        polje = vrednost;
        OnPropertyChanged(naziv);
        OnPropertyChanged(nameof(IsValid));
    }

    public string Error => string.Empty;
    public string this[string columnName] => Validiraj(columnName) ?? string.Empty;
    public bool IsValid => ValidiranaSvojstva.All(svojstvo => Validiraj(svojstvo) == null);
    protected virtual string[] ValidiranaSvojstva => Array.Empty<string>();

    protected virtual string? Validiraj(string svojstvo)
    {
        return null;
    }

    protected static string? ProveriTekst(string? tekst)
    {
        if (string.IsNullOrWhiteSpace(tekst))
        {
            return PorukaObavezno;
        }
        return tekst.Contains('|') ? "Znak '|' nije dozvoljen." : null;
    }

    protected static string? ProveriFormat(string? tekst, string regex, string opis)
    {
        if (string.IsNullOrWhiteSpace(tekst))
        {
            return PorukaObavezno;
        }
        return Regex.IsMatch(tekst.Trim(), regex) ? null : "Neispravan format: " + opis;
    }

    protected static string? ProveriCeoBroj(string? tekst, int min, int max)
    {
        if (string.IsNullOrWhiteSpace(tekst))
        {
            return PorukaObavezno;
        }
        return int.TryParse(tekst.Trim(), out int broj) && broj >= min && broj <= max
            ? null
            : $"Unesite ceo broj od {min} do {max}.";
    }

    protected static bool PokusajDecimalni(string? tekst, out decimal broj)
    {
        string normalizovano = (tekst ?? string.Empty).Trim().Replace(',', '.');
        return decimal.TryParse(normalizovano, NumberStyles.Number, CultureInfo.InvariantCulture, out broj);
    }
}
