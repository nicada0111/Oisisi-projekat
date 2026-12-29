using System.Globalization;
using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.DTO;

public class KupovinaDTO : OsnovniDTO
{
    public int Id { get; }
    public int KnjigaId { get; }
    public string Isbn { get; }
    public string NazivKnjige { get; }
    public string Cena { get; }
    public DateTime DatumKupovine { get; }
    public int Ocena { get; }
    public string Komentar { get; }

    public KupovinaDTO(Kupovina kupovina)
    {
        Id = kupovina.Id;
        KnjigaId = kupovina.KnjigaId;
        Isbn = kupovina.Knjiga?.Isbn ?? string.Empty;
        NazivKnjige = kupovina.Knjiga?.Naziv ?? string.Empty;
        Cena = (kupovina.Knjiga?.Cena ?? 0).ToString("0.00", CultureInfo.InvariantCulture);
        DatumKupovine = kupovina.DatumKupovine;
        Ocena = kupovina.Ocena;
        Komentar = kupovina.Komentar;
    }
}
