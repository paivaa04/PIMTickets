using Microsoft.EntityFrameworkCore;
using Empresa.Models;


namespace SistemaChamadosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }




        public DbSet<Login> Logins
        {
            get; set; }
    }
   
}   
