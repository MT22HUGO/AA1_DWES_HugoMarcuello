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
    private readonly IRecetaRepository _recetaRepository;
    private readonly IIngredienteRepository _ingredienteRepository;

    public RecetaIngredienteController(
        IRecetaIngredienteRepository repository,
        IRecetaRepository recetaRepository,
        IIngredienteRepository ingredienteRepository)
    {
        _repository = repository;
        _recetaRepository = recetaRepository;
        _ingredienteRepository = ingredienteRepository;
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
        if (await _recetaRepository.GetByIdAsync(recetaIngredienteInDto.RecetaId) == null
            || await _ingredienteRepository.GetByIdAsync(recetaIngredienteInDto.IngredienteId) == null)
        {
            return NotFound();
        }

        var recetaIngrediente = new RecetaIngrediente
        {
            RecetaId = recetaIngredienteInDto.RecetaId,
            IngredienteId = recetaIngredienteInDto.IngredienteId,
            Cantidad = recetaIngredienteInDto.Cantidad,
            Unidad = recetaIngredienteInDto.Unidad
        };

        int idRecetaIngrediente = await _repository.AddAsync(recetaIngrediente);
        var createdRecetaIngrediente = await _repository.GetByIdAsync(idRecetaIngrediente);
        if (createdRecetaIngrediente == null)
        {
            return Problem("No se pudo recuperar la relación recién creada.");
        }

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

        if (await _recetaRepository.GetByIdAsync(recetaIngredienteInDto.RecetaId) == null
            || await _ingredienteRepository.GetByIdAsync(recetaIngredienteInDto.IngredienteId) == null)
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