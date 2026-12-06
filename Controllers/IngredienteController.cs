using AA1_DWES_HugoMarcuello.Dtos;
using AA1_DWES_HugoMarcuello.Models;
using AA1_DWES_HugoMarcuello.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AA1_DWES_HugoMarcuello.Controllers;

[ApiController]
[Route("[controller]")]
public class IngredienteController : ControllerBase
{
    private readonly IIngredienteRepository _repository;

    public IngredienteController(IIngredienteRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Ingrediente>>> GetIngredientes()
    {
        var ingredientes = await _repository.GetAllAsync();
        return Ok(ingredientes);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ingrediente?>> GetIngredienteById(int id)
    {
        var ingrediente = await _repository.GetByIdAsync(id);
        if (ingrediente == null)
        {
            return NotFound();
        }

        return Ok(ingrediente);
    }

    [HttpPost]
    public async Task<ActionResult<IngredienteOutDto>> CreateIngrediente(IngredienteInDto ingredienteInDto)
    {
        var ingrediente = new Ingrediente
        {
            Nombre = ingredienteInDto.Nombre,
            Descripcion = ingredienteInDto.Descripcion
        };

        int idIngrediente = await _repository.AddAsync(ingrediente);
        var ingredienteOutDto = new IngredienteOutDto
        {
            Id = idIngrediente,
            Nombre = ingrediente.Nombre,
            Descripcion = ingrediente.Descripcion
        };

        return CreatedAtAction(nameof(GetIngredienteById), new { id = idIngrediente }, ingredienteOutDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateIngrediente(int id, IngredienteInDto ingredienteInDto)
    {
        var existingIngrediente = await _repository.GetByIdAsync(id);
        if (existingIngrediente == null)
        {
            return NotFound();
        }

        existingIngrediente.Nombre = ingredienteInDto.Nombre;
        existingIngrediente.Descripcion = ingredienteInDto.Descripcion;

        await _repository.UpdateAsync(existingIngrediente);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIngrediente(int id)
    {
        var ingrediente = await _repository.GetByIdAsync(id);
        if (ingrediente == null)
        {
            return NotFound();
        }
        await _repository.DeleteAsync(id);
        return NoContent();
    }
}
