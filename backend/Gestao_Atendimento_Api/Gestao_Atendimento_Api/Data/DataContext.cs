using Gestao_Atendimento_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestao_Atendimento_Api.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Usuario> usuarios => Set<Usuario>();
        public DbSet<Senha> senhas => Set<Senha>();
        public DbSet<Atendimento> atendimentos => Set<Atendimento>();
    }
}
