namespace Hackathon2026; // namespace está permitindo que pode coloca espaçamento no nome, Hackathon é nome do projeto

public class Participante
{
    public string Nome { get; set; }
    public string Email { get; set; }
    public bool NecessitaSuporteLibras { get; set; }
    public Participante(string nome, string email, bool suporteLibras)
    {
        Nome = nome;
        Email = email;
        NecessitaSuporteLibras = suporteLibras;
    }
}
