using Microsoft.EntityFrameworkCore;
using PlanoSaudeSimulador.Models;

namespace PlanoSaudeSimulador.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) {}

        public DbSet<Paciente> Pacientes {get; set;}
        public DbSet<Agendamento> Agendamentos {get; set;}

    }
}