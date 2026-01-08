using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using webApi.Domain.Models;

namespace webApi.Infraestrutura
{
    public class Banco : DbContext
    {
        public DbSet<Funcionario> Funcionarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
          => optionsBuilder.UseNpgsql(
              "Server=localhost;" +
              "Port=5432;Database=primeira_api;" +
              "User Id=postgres;" +
              "Password=noah1502;");
            
        
    }
}
