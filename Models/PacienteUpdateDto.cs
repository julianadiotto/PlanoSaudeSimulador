namespace PlanoSaudeSimulador.Models
{
    public class PacienteUpdateDto
    {
        public string Paciente_nome {get; set;} = null!;
        public string CPF {get; set;} = null!;
        public string Email {get; set;} = null;
    }
}