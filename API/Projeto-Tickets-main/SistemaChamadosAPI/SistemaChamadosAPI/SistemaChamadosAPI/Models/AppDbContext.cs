using Microsoft.EntityFrameworkCore;

namespace SistemaChamadosAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Aqui você adiciona as tabelas (DbSet) que quer mapear
        public DbSet<Chamado> Chamados { get; set; }
    }
}
