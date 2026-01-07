using API_Participantes.Application.Dtos;
using API_Participantes.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace API_Participantes.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class ParticipanteController : Controller
{

    private readonly ParticipanteService _service;
    public ParticipanteController(ParticipanteService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ListarParticipantes()
    {
        return Ok(_service.Listar());
    }

    [HttpGet("{id}")]
    public IActionResult BuscaPorId(Guid id)
    {
        var participante = _service.BuscarPorId(id);
        if (participante == null)
            return NotFound();

        return Ok(participante);
    }

    [HttpPost]
    public IActionResult CriarParticipante(CriarParticipanteDto dto)
    {
        var participante = _service.CriarParticipante(dto);
        return Created("", participante);
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, AtualizarParticipanteDto dto)
    {
        var atualizado = _service.Atualizar(id, dto);
        if(!atualizado) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var sucesso = _service.Desativar(id);
        if(!sucesso) return NotFound();

        return NoContent();
    }

}
