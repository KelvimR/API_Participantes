namespace API_Participantes.Domain.Entities;

public class Participante
{
    public Guid Id { get; set; }
    public string Nome { get; set; }
    public string Cpf { get; set; }
    public string Email { get; set; }
    public bool Ativo { get; set; }
}
