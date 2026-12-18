using SajamKnjiga.Core.Models;

namespace SajamKnjiga.WpfClient.DTO;

public class KupovinaDTO : OsnovniDTO
{
    public int Id { get; }
    public string NazivKnjige { get; }
    public DateTime DatumKupovine { get; }
    public int Ocena { get; }
    public string Komentar { get; }

    public KupovinaDTO(Kupovina kupovina)
    {
        Id = kupovina.Id;
        NazivKnjige = kupovina.Knjiga?.Naziv ?? string.Empty;
        DatumKupovine = kupovina.DatumKupovine;
        Ocena = kupovina.Ocena;
        Komentar = kupovina.Komentar;
    }
}
