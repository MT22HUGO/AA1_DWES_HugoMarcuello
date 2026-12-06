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
    public RecetaController(IRecetaRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Receta>>> GetRecetas()
    {
        var recetas = await _repository.GetAllAsync();
        return Ok(recetas);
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