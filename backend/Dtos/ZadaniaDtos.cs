
using System.ComponentModel.DataAnnotations;

namespace MateMin.Backend.Dtos;

public record ZadanieListaDto(
    int Id,
    string Tresc,
    string Status,
    DateTime DataDodania,
    int? DzialId,
    string? DzialNazwa
);

public record RozwiazanieSkrotDto(
    int Id,
    string Tresc,
    DateTime DataDodania,
    string AutorNazwa,
    double SredniaOcena
);

public record ZadanieSzczegolyDto(
    int Id,
    string Tresc,
    string Status,
    DateTime DataDodania,
    int? DzialId,
    string? DzialNazwa,
    string AutorNazwa,
    IReadOnlyList<RozwiazanieSkrotDto> Rozwiazania
);

public class CreateZadanieDto
{
    [Required]
    [MinLength(10)]
    public string Tresc { get; set; } = string.Empty;

    public int? DzialId { get; set; }

    [Range(1, int.MaxValue)]
    public int AutorId { get; set; }
}
