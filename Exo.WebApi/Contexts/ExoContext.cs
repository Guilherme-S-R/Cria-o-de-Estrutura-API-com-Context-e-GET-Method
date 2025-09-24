using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Exo.WebApi.Contexts
{
    public class ExoContext : DbContext
    {
        public ExoContext()
        {
        }

        public ExoContext(DbContextOptions<ExoContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Opção 1: Autenticação SQL Server (usuário/senha)
                //optionsBuilder.UseSqlServer("Server=localhost;Database=ExoApi;User ID=sa;Password=admin;Trusted_Connection=False;");

                // Opção 2: Autenticação via Windows
                optionsBuilder.UseSqlServer(@"Server=KODE\EROS;Database=ExoApi;Trusted_Connection=True;");
            }
        }

        public DbSet<Projeto> Projetos { get; set; }
    }
}
