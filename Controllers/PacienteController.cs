
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlanoSaudeSimulador.Data;
using PlanoSaudeSimulador.Models;

namespace PlanoSaudeSimulador.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PacienteController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        public PacienteController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<ActionResult<Paciente>> AddPaciente(Paciente paciente)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _appDbContext.Pacientes.Add(paciente);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPaciente), new { id = paciente.Id }, paciente);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Paciente>>> GetPacientes()
        {

            var pacientes = await _appDbContext.Pacientes
            .Include(p => p.Agendamentos)
            .ToListAsync();

            return Ok(pacientes);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Paciente>> GetPaciente(int id)
        {
            var paciente = await _appDbContext.Pacientes
            .Include(p => p.Agendamentos)
            .FirstOrDefaultAsync(p => p.Id == id);

            if (paciente == null)
            {
                return NotFound("Paciente não encontrado.");
            }

            return Ok(paciente);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaciente(int id, [FromBody] PacienteUpdateDto dto)
        {
            var pacienteExistente = await _appDbContext.Pacientes.FindAsync(id);
            if (pacienteExistente == null) return NotFound("Paciente não encontrado.");

            if (string.IsNullOrEmpty(dto.Paciente_nome)) ModelState.Remove("Paciente_nome");
            if (string.IsNullOrEmpty(dto.CPF)) ModelState.Remove("CPF");
            if (string.IsNullOrEmpty(dto.Email)) ModelState.Remove("Email");

            // 3. Valida o estado do modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Se o usuário mandou o nome no Scalar, atualiza. Se não mandou, mantém o antigo.
            if (!string.IsNullOrEmpty(dto.Paciente_nome))
                pacienteExistente.Paciente_nome = dto.Paciente_nome;

            if (!string.IsNullOrEmpty(dto.CPF))
                pacienteExistente.CPF = dto.CPF;

            if (!string.IsNullOrEmpty(dto.Email))
                pacienteExistente.Email = dto.Email;

            await _appDbContext.SaveChangesAsync();
            return Ok(pacienteExistente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaciente(int id)
        {
            var paciente = await _appDbContext.Pacientes.FindAsync(id);

            if (paciente == null)
            {
                return NotFound("Paciente não encontrado.");
            }

            _appDbContext.Pacientes.Remove(paciente);
            await _appDbContext.SaveChangesAsync();

            return Ok("Paciente deletado com sucesso!");
        }
    }
}