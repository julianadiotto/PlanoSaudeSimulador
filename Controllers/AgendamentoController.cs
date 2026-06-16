using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanoSaudeSimulador.Data;
using PlanoSaudeSimulador.Models;

namespace PlanoSaudeSimulador.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgendamentoController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public AgendamentoController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<ActionResult<Agendamento>> AddAgendamento(Agendamento agendamento)
        {
            var pacienteExiste = await _appDbContext.Pacientes.FindAsync(agendamento.PacienteId);
            if (pacienteExiste == null)
            {
                return BadRequest("O Paciente informado não existe.");
            }
            // Evita que o EF tente criar um novo paciente se o objeto Paciente for enviado junto
            agendamento.Paciente = null!;

            _appDbContext.Agendamentos.Add(agendamento);
            await _appDbContext.SaveChangesAsync();

            // 3. Força o EF a carregar os dados do paciente para devolver no JSON de resposta
            await _appDbContext.Entry(agendamento).Reference(a => a.Paciente).LoadAsync();

            return CreatedAtAction(nameof(GetAgendamento), new { id = agendamento.Id }, agendamento);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Agendamento>>> GetAgendamentos()
        {
            var agendamentos = await _appDbContext.Agendamentos
                .Include(a => a.Paciente)
                .AsNoTracking() // Desliga o rastreamento para podermos limpar a propriedade visualmente
                .ToListAsync();

            foreach (var agendamento in agendamentos)
            {
                if (agendamento.Paciente != null)
                {
                    // Força a lista interna de agendamentos do paciente a ficar vazia/nula na resposta
                    agendamento.Paciente.Agendamentos = null!;
                }
            }

            return Ok(agendamentos);
        }
        [HttpGet("{id}")]

        public async Task<ActionResult<Agendamento>> GetAgendamento(int id)
        {
            var agendamento = await _appDbContext.Agendamentos.Include(a => a.Paciente).FirstOrDefaultAsync(a => a.Id == id);
            if (agendamento == null)
            {
                return NotFound("Agendamento não encontrado.");
            }

            return Ok(agendamento);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAgendamento(int id, [FromBody] AgendamentoUpdateDto dto)
        {
            var agendamentoExistente = await _appDbContext.Agendamentos.FindAsync(id);
            if (agendamentoExistente == null) return NotFound("Agendamento não encontrado.");

            // Remove a validação automática da Especialidade se ela veio nula no JSON
            if (string.IsNullOrEmpty(dto.Especialidade))
            {
                ModelState.Remove("Especialidade");
            }

            // Valida o restante do modelo (Data e PacienteId)
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Se o usuário mandou uma nova data, atualiza
            if (dto.DataHora.HasValue)
                agendamentoExistente.DataHora = dto.DataHora.Value;

            // Se o usuário mandou uma especialidade (não veio em branco), atualiza
            if (!string.IsNullOrEmpty(dto.Especialidade))
                agendamentoExistente.Especialidade = dto.Especialidade;
           
            // Se veio um novo PacienteId, valida e atualiza
            if (dto.PacienteId.HasValue)
            {
                var pacienteExiste = await _appDbContext.Pacientes.AnyAsync(p => p.Id == dto.PacienteId.Value);
                if (!pacienteExiste) return BadRequest("O PacienteId informado não existe.");

                agendamentoExistente.PacienteId = dto.PacienteId.Value;
            }

            await _appDbContext.SaveChangesAsync();
            return Ok(agendamentoExistente);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAgendamento(int id)
        {
            var agendamento = await _appDbContext.Agendamentos.FindAsync(id);

            if (agendamento == null)
                return NotFound("Agendamento não encontrado.");

            _appDbContext.Agendamentos.Remove(agendamento);

            await _appDbContext.SaveChangesAsync();

            return Ok("Agendamento deletado com sucesso!");
        }

    }
}
