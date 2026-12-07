using AA1_DWES_HugoMarcuello.Dtos;
using AA1_DWES_HugoMarcuello.Models;
using AA1_DWES_HugoMarcuello.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AA1_DWES_HugoMarcuello.Controllers;

[ApiController]
[Route("[controller]")]
public class RecetaIngredienteController : ControllerBase
{
    private readonly IRecetaIngredienteRepository _repository;

    public RecetaIngredienteController(IRecetaIngredienteRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<RecetaIngrediente>>> GetRecetaIngredientes()
    {
        var recetaIngredientes = await _repository.GetAllAsync();
        return Ok(recetaIngredientes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RecetaIngrediente?>> GetRecetaIngredienteById(int id)
    {
        var recetaIngrediente = await _repository.GetByIdAsync(id);
        if (recetaIngrediente == null)
        {
            return NotFound();
        }

        return Ok(recetaIngrediente);
    }

    [HttpPost]
    public async Task<ActionResult<RecetaIngredienteOutDto>> CreateRecetaIngrediente(
        RecetaIngredienteInDto recetaIngredienteInDto)
    {
        var recetaIngrediente = new RecetaIngrediente
        {
            RecetaId = recetaIngredienteInDto.RecetaId,
            IngredienteId = recetaIngredienteInDto.IngredienteId,
            Cantidad = recetaIngredienteInDto.Cantidad,
            Unidad = recetaIngredienteInDto.Unidad
        };

        int idRecetaIngrediente = await _repository.AddAsync(recetaIngrediente);
        var createdRecetaIngrediente = await _repository.GetByIdAsync(idRecetaIngrediente);
        var recetaIngredienteOutDto = new RecetaIngredienteOutDto
        {
            Id = createdRecetaIngrediente.Id,
            RecetaId = createdRecetaIngrediente.RecetaId,
            IngredienteId = createdRecetaIngrediente.IngredienteId,
            Cantidad = createdRecetaIngrediente.Cantidad,
            Unidad = createdRecetaIngrediente.Unidad,
            NombreIngrediente = createdRecetaIngrediente.NombreIngrediente
        };

        return CreatedAtAction(nameof(GetRecetaIngredienteById),new { id = idRecetaIngrediente },recetaIngredienteOutDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRecetaIngrediente(int id, RecetaIngredienteInDto recetaIngredienteInDto)
    {
        var existingRecetaIngrediente = await _repository.GetByIdAsync(id);
        if (existingRecetaIngrediente == null)
        {
            return NotFound();
        }

        existingRecetaIngrediente.RecetaId = recetaIngredienteInDto.RecetaId;
        existingRecetaIngrediente.IngredienteId = recetaIngredienteInDto.IngredienteId;
        existingRecetaIngrediente.Cantidad = recetaIngredienteInDto.Cantidad;
        existingRecetaIngrediente.Unidad = recetaIngredienteInDto.Unidad;

        await _repository.UpdateAsync(existingRecetaIngrediente);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRecetaIngrediente(int id)
    {
        var recetaIngrediente = await _repository.GetByIdAsync(id);
        if (recetaIngrediente == null)
        {
            return NotFound();
        }
        await _repository.DeleteAsync(id);
        return NoContent();
    }
}