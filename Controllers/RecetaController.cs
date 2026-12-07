using Microsoft.AspNetCore.Mvc;
using AA1_DWES_HugoMarcuello.Models;
using AA1_DWES_HugoMarcuello.Repositories;
using AA1_DWES_HugoMarcuello.Dtos;

namespace AA1_DWES_HugoMarcuello.Controllers;

[ApiController]
[Route("[controller]")]
public class RecetaController : ControllerBase
{
    private readonly IRecetaRepository _repository;
    private readonly IPasoRepository _pasoRepository;
    private readonly IValoracionRepository _valoracionRepository;
    private readonly IRecetaIngredienteRepository _recetaIngredienteRepository;

    public RecetaController(
        IRecetaRepository repository,
        IPasoRepository pasoRepository,
        IValoracionRepository valoracionRepository,
        IRecetaIngredienteRepository recetaIngredienteRepository)
    {
        _repository = repository;
        _pasoRepository = pasoRepository;
        _valoracionRepository = valoracionRepository;
        _recetaIngredienteRepository = recetaIngredienteRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Receta>>> GetRecetas(
        [FromQuery] string? nombre,
        [FromQuery] Dificultad? dificultad,
        [FromQuery] string ordenarPor = "nombre",
        [FromQuery] string direccion = "asc")
    {
        if (dificultad.HasValue && !Enum.IsDefined(typeof(Dificultad), dificultad.Value))
        {
            return BadRequest("La dificultad debe ser 0, 1 o 2.");
        }

        if (!string.Equals(ordenarPor, "nombre", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(ordenarPor, "tiempoPreparacion", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Ordena por 'nombre' o 'tiempoPreparacion'.");
        }

        if (!string.Equals(direccion, "asc", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(direccion, "desc", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("La dirección debe ser 'asc' o 'desc'.");
        }

        var recetas = await _repository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            recetas = recetas
                .Where(receta => receta.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (dificultad.HasValue)
        {
            recetas = recetas.Where(receta => receta.Dificultad == dificultad.Value).ToList();
        }

        var descendente = string.Equals(direccion, "desc", StringComparison.OrdinalIgnoreCase);
        if (string.Equals(ordenarPor, "nombre", StringComparison.OrdinalIgnoreCase))
        {
            recetas = descendente
                ? recetas.OrderByDescending(receta => receta.Nombre).ToList()
                : recetas.OrderBy(receta => receta.Nombre).ToList();
        }
        else
        {
            recetas = descendente
                ? recetas.OrderByDescending(receta => receta.TiempoPreparacion).ToList()
                : recetas.OrderBy(receta => receta.TiempoPreparacion).ToList();
        }

        return Ok(recetas);
    }

    [HttpGet("estadisticas")]
    public async Task<IActionResult> GetEstadisticas()
    {
        var recetas = await _repository.GetAllAsync();

        return Ok(new
        {
            totalRecetas = recetas.Count,
            tiempoPromedio = recetas.Count == 0 ? (double?)null : recetas.Average(receta => receta.TiempoPreparacion),
            tiempoMinimo = recetas.Count == 0 ? (int?)null : recetas.Min(receta => receta.TiempoPreparacion),
            tiempoMaximo = recetas.Count == 0 ? (int?)null : recetas.Max(receta => receta.TiempoPreparacion),
        });
    }

    [HttpGet("{id:int}/estadisticas")]
    public async Task<IActionResult> GetEstadisticasByRecetaId(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }

        var valoraciones = (await _valoracionRepository.GetAllAsync())
            .Where(valoracion => valoracion.RecetaId == id)
            .ToList();
        var pasos = (await _pasoRepository.GetAllAsync()).Count(paso => paso.RecetaId == id);
        var ingredientes = (await _recetaIngredienteRepository.GetAllAsync())
            .Count(ingrediente => ingrediente.RecetaId == id);

        return Ok(new
        {
            recetaId = id,
            totalValoraciones = valoraciones.Count,
            puntuacionPromedio = valoraciones.Count == 0
                ? (double?)null
                : valoraciones.Average(valoracion => valoracion.Puntuacion),
            puntuacionMinima = valoraciones.Count == 0
                ? (int?)null
                : valoraciones.Min(valoracion => valoracion.Puntuacion),
            puntuacionMaxima = valoraciones.Count == 0
                ? (int?)null
                : valoraciones.Max(valoracion => valoracion.Puntuacion),
            totalPasos = pasos,
            totalIngredientes = ingredientes
        });
    }

    [HttpGet("{id:int}/pasos")]
    public async Task<ActionResult<List<Paso>>> GetPasosByRecetaId(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }

        var pasos = await _pasoRepository.GetAllAsync();
        return Ok(pasos.Where(paso => paso.RecetaId == id).ToList());
    }

    [HttpGet("{id:int}/valoraciones")]
    public async Task<ActionResult<List<Valoracion>>> GetValoracionesByRecetaId(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }

        var valoraciones = await _valoracionRepository.GetAllAsync();
        return Ok(valoraciones.Where(valoracion => valoracion.RecetaId == id).ToList());
    }

    [HttpGet("{id:int}/ingredientes")]
    public async Task<ActionResult<List<RecetaIngrediente>>> GetIngredientesByRecetaId(int id)
    {
        if (await _repository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }

        var ingredientes = await _recetaIngredienteRepository.GetAllAsync();
        return Ok(ingredientes.Where(ingrediente => ingrediente.RecetaId == id).ToList());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Receta?>> GetRecetaById(int id)
    {
        var receta = await _repository.GetByIdAsync(id);
        if (receta == null)
        {
            return NotFound();
        }
        return Ok(receta);
    }

    [HttpPost]
    public async Task<ActionResult<RecetaOutDto>> CreateReceta(RecetaInDto recetaInDto)
    {
        var receta = new Receta
        {
            Nombre = recetaInDto.Nombre,
            Descripcion = recetaInDto.Descripcion,
            TiempoPreparacion = recetaInDto.TiempoPreparacion,
            Dificultad = recetaInDto.Dificultad,
            NumeroPersonas = recetaInDto.NumeroPersonas,
            Publicada = recetaInDto.Publicada,
            ImagenUrl = recetaInDto.ImagenUrl
        };
        int idReceta = await _repository.AddAsync(receta);

        var recetaOutDto = new RecetaOutDto
        {
            Id = idReceta,
            Nombre = receta.Nombre,
            Descripcion = receta.Descripcion,
            TiempoPreparacion = receta.TiempoPreparacion,
            Dificultad = receta.Dificultad,
            NumeroPersonas = receta.NumeroPersonas,
            FechaCreacion = receta.FechaCreacion,
            Publicada = receta.Publicada,
            ImagenUrl = receta.ImagenUrl
        };
        return CreatedAtAction(nameof(GetRecetaById), new { id = idReceta }, recetaOutDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateReceta(int id, RecetaInDto recetaInDto)
    {
        var existingReceta = await _repository.GetByIdAsync(id);
        if (existingReceta == null)
        {
            return NotFound();
        }

        existingReceta.Nombre = recetaInDto.Nombre;
        existingReceta.Descripcion = recetaInDto.Descripcion;
        existingReceta.TiempoPreparacion = recetaInDto.TiempoPreparacion;
        existingReceta.Dificultad = recetaInDto.Dificultad;
        existingReceta.NumeroPersonas = recetaInDto.NumeroPersonas;
        existingReceta.Publicada = recetaInDto.Publicada;
        existingReceta.ImagenUrl = recetaInDto.ImagenUrl;

        await _repository.UpdateAsync(existingReceta);
        return NoContent();
    }

    [HttpDelete("{id}")]
       public async Task<IActionResult> DeleteReceta(int id)
       {
           var receta = await _repository.GetByIdAsync(id);
           if (receta == null)
           {
               return NotFound();
           }
           await _repository.DeleteAsync(id);
           return NoContent();
       }
}