using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PlanoSaudeSimulador.Models
{
    public class Agendamento
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DataHora { get; set; }           

        [Required(ErrorMessage = "Especialidade é um campo obrigatório")]
        [MaxLength(20, ErrorMessage = "Especialidade precisa ter no máximo 20 caracteres")]
        public string Especialidade { get; set; }
      
        public int PacienteId { get; set; }

        [ForeignKey("PacienteId")]
        public Paciente Paciente { get; set; } = null!;
    }
}