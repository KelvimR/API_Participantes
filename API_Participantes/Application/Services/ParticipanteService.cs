using API_Participantes.Application.Dtos;
using API_Participantes.Domain.Entities;

namespace API_Participantes.Application.Services;

public class ParticipanteService
{
    private static readonly List<Participante> _participantes = new();
    
    public IEnumerable<Participante> Listar()
    {
        return _participantes;
    }

    public Participante? BuscarPorId(Guid id)
    {
        return _participantes.FirstOrDefault(p => p.Id == id);
    }

    public Participante CriarParticipante(CriarParticipanteDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Cpf))
            throw new Exception("CPF é obrigatório.");

        if (!dto.Email.Contains("@"))
            throw new Exception("Email inválido.");

        var participante = new Participante
        {
            Id = Guid.NewGuid(),
            Nome = dto.Nome,
            Cpf = dto.Cpf,
            Email = dto.Email,
            Ativo = true
        };

        _participantes.Add(participante);
        return participante;
    }

    public bool Desativar(Guid id)
    {
        var participante = BuscarPorId(id);
        if (participante == null) return false;

        participante.Ativo = false;
        return true;

    }

    public bool Atualizar(Guid id, AtualizarParticipanteDto dto)
    {
        var participante = BuscarPorId(id);
        if (participante == null) return false;

        participante.Nome = dto.Nome;
        participante.Email = dto.Email;

        return true;
    }
}
