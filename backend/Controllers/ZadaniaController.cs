using MateMin.Backend.Data;
using MateMin.Backend.Dtos;
using MateMin.Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MateMin.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ZadaniaController : ControllerBase
{
    private readonly MateMinDbContext _dbContext;

    public ZadaniaController(MateMinDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET: api/zadania?dzialId=1&search=funkcja
    [HttpGet]
    public async Task<ActionResult<List<ZadanieListaDto>>> GetZatwierdzoneZadania(
        [FromQuery] int? dzialId = null,
        [FromQuery] string? search = null)
    {
        var query = _dbContext.Zadania
            .AsNoTracking()
            .Include(z => z.Dzial)
            .Where(z => z.Status == StatusZadania.ZATWIERDZONE);

        if (dzialId.HasValue)
        {
            query = query.Where(z => z.DzialId == dzialId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var szukanaFraza = search.Trim().ToLower();
            query = query.Where(z => z.Tresc.ToLower().Contains(szukanaFraza));
        }

        var zadania = await query
            .OrderByDescending(z => z.DataDodania)
            .Select(z => new ZadanieListaDto(
                z.Id,
                z.Tresc,
                z.Status.ToString(),
                z.DataDodania,
                z.DzialId,
                z.Dzial != null ? z.Dzial.Nazwa : null
            ))
            .ToListAsync();

        return Ok(zadania);
    }

    // GET: api/zadania/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ZadanieSzczegolyDto>> GetZadanie(int id)
    {
        var zadanie = await _dbContext.Zadania
            .AsNoTracking()
            .Include(z => z.Dzial)
            .Include(z => z.Autor)
            .Include(z => z.Rozwiazania)
                .ThenInclude(r => r.Autor)
            .Include(z => z.Rozwiazania)
                .ThenInclude(r => r.Oceny)
            .FirstOrDefaultAsync(z => z.Id == id);

        if (zadanie == null)
        {
            return NotFound();
        }

        var wynik = new ZadanieSzczegolyDto(
            zadanie.Id,
            zadanie.Tresc,
            zadanie.Status.ToString(),
            zadanie.DataDodania,
            zadanie.DzialId,
            zadanie.Dzial?.Nazwa,
            zadanie.Autor.NazwaUzytkownika,
            zadanie.Rozwiazania
                .Select(r => new RozwiazanieSkrotDto(
                    r.Id,
                    r.Tresc,
                    r.DataDodania,
                    r.Autor.NazwaUzytkownika,
                    r.Oceny.Count == 0 ? 0.0 : r.Oceny.Average(o => o.Wartosc)
                ))
                .ToList()
        );

        return Ok(wynik);
    }

    // POST: api/zadania
    [HttpPost]
    public async Task<IActionResult> CreateZadanie(
        [FromBody] CreateZadanieDto dto)
    {
        var autorIstnieje = await _dbContext.Uczniowie
            .AnyAsync(u => u.Id == dto.AutorId);

        if (!autorIstnieje)
        {
            return BadRequest("Podany autor nie istnieje.");
        }

        if (dto.DzialId.HasValue)
        {
            var dzialIstnieje = await _dbContext.Dzialy
                .AnyAsync(d => d.Id == dto.DzialId.Value);

            if (!dzialIstnieje)
            {
                return BadRequest("Podany dzia³ nie istnieje.");
            }
        }

        var zadanie = new Zadanie
        {
            Tresc = dto.Tresc,
            DzialId = dto.DzialId,
            AutorId = dto.AutorId,
            Status = StatusZadania.OCZEKUJACE
        };

        _dbContext.Zadania.Add(zadanie);
        await _dbContext.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetZadanie),
            new { id = zadanie.Id },
            zadanie
        );
    }
}
