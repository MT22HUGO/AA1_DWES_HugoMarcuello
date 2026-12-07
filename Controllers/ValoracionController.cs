using AA1_DWES_HugoMarcuello.Dtos;
using AA1_DWES_HugoMarcuello.Models;
using AA1_DWES_HugoMarcuello.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AA1_DWES_HugoMarcuello.Controllers;

[ApiController]
[Route("[controller]")]
public class ValoracionController : ControllerBase
{
    private readonly IValoracionRepository _repository;
    private readonly IRecetaRepository _recetaRepository;

    public ValoracionController(IValoracionRepository repository, IRecetaRepository recetaRepository)
    {
        _repository = repository;
        _recetaRepository = recetaRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Valoracion>>> GetValoraciones()
    {
        var valoraciones = await _repository.GetAllAsync();
        return Ok(valoraciones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Valoracion?>> GetValoracionById(int id)
    {
        var valoracion = await _repository.GetByIdAsync(id);
        if (valoracion == null)
        {
            return NotFound();
        }

        return Ok(valoracion);
    }

    [HttpPost]
    public async Task<ActionResult<ValoracionOutDto>> CreateValoracion(ValoracionInDto valoracionInDto)
    {
        if (await _recetaRepository.GetByIdAsync(valoracionInDto.RecetaId) == null)
        {
            return NotFound();
        }

        var valoracion = new Valoracion
        {
            RecetaId = valoracionInDto.RecetaId,
            Puntuacion = valoracionInDto.Puntuacion,
            Comentario = valoracionInDto.Comentario
        };

        int idValoracion = await _repository.AddAsync(valoracion);
        var valoracionOutDto = new ValoracionOutDto
        {
            Id = idValoracion,
            RecetaId = valoracion.RecetaId,
            Puntuacion = valoracion.Puntuacion,
            Comentario = valoracion.Comentario,
            Fecha = valoracion.Fecha
        };

        return CreatedAtAction(nameof(GetValoracionById), new { id = idValoracion }, valoracionOutDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateValoracion(int id, ValoracionInDto valoracionInDto)
    {
        var existingValoracion = await _repository.GetByIdAsync(id);
        if (existingValoracion == null)
        {
            return NotFound();
        }

        if (await _recetaRepository.GetByIdAsync(valoracionInDto.RecetaId) == null)
        {
            return NotFound();
        }

        existingValoracion.RecetaId = valoracionInDto.RecetaId;
        existingValoracion.Puntuacion = valoracionInDto.Puntuacion;
        existingValoracion.Comentario = valoracionInDto.Comentario;

        await _repository.UpdateAsync(existingValoracion);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteValoracion(int id)
    {
        var valoracion = await _repository.GetByIdAsync(id);
        if (valoracion == null)
        {
            return NotFound();
        }
        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
