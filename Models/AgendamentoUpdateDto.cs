namespace PlanoSaudeSimulador.Models
{
    public class AgendamentoUpdateDto

    {
        public DateTime? DataHora { get; set; }
        public string Especialidade { get; set; } = null!;
        public int? PacienteId { get; set; }
    }
}