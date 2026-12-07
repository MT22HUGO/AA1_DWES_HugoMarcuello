using AA1_DWES_HugoMarcuello.Dtos;
using AA1_DWES_HugoMarcuello.Models;
using AA1_DWES_HugoMarcuello.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AA1_DWES_HugoMarcuello.Controllers;

[ApiController]
[Route("[controller]")]
public class PasoController : ControllerBase
{
    private readonly IPasoRepository _repository;
    private readonly IRecetaRepository _recetaRepository;

    public PasoController(IPasoRepository repository, IRecetaRepository recetaRepository)
    {
        _repository = repository;
        _recetaRepository = recetaRepository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Paso>>> GetPasos()
    {
        var pasos = await _repository.GetAllAsync();
        return Ok(pasos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Paso?>> GetPasoById(int id)
    {
        var paso = await _repository.GetByIdAsync(id);
        if (paso == null)
        {
            return NotFound();
        }

        return Ok(paso);
    }

    [HttpPost]
    public async Task<ActionResult<PasoOutDto>> CreatePaso(PasoInDto pasoInDto)
    {
        if (await _recetaRepository.GetByIdAsync(pasoInDto.RecetaId) == null)
        {
            return NotFound();
        }

        var paso = new Paso
        {
            RecetaId = pasoInDto.RecetaId,
            NumeroPaso = pasoInDto.NumeroPaso,
            Instrucciones = pasoInDto.Instrucciones,
            TiempoEstimado = pasoInDto.TiempoEstimado
        };

        int idPaso = await _repository.AddAsync(paso);
        var pasoOutDto = new PasoOutDto
        {
            Id = idPaso,
            RecetaId = paso.RecetaId,
            NumeroPaso = paso.NumeroPaso,
            Instrucciones = paso.Instrucciones,
            TiempoEstimado = paso.TiempoEstimado
        };

        return CreatedAtAction(nameof(GetPasoById), new { id = idPaso }, pasoOutDto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePaso(int id, PasoInDto pasoInDto)
    {
        var existingPaso = await _repository.GetByIdAsync(id);
        if (existingPaso == null)
        {
            return NotFound();
        }

        if (await _recetaRepository.GetByIdAsync(pasoInDto.RecetaId) == null)
        {
            return NotFound();
        }

        existingPaso.RecetaId = pasoInDto.RecetaId;
        existingPaso.NumeroPaso = pasoInDto.NumeroPaso;
        existingPaso.Instrucciones = pasoInDto.Instrucciones;
        existingPaso.TiempoEstimado = pasoInDto.TiempoEstimado;

        await _repository.UpdateAsync(existingPaso);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePaso(int id)
    {
        var paso = await _repository.GetByIdAsync(id);
        if (paso == null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(id);
        return NoContent();
    }
}