using Gestao_Atendimento_Api.Data;
using Gestao_Atendimento_Api.Interfaces;
using Gestao_Atendimento_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestao_Atendimento_Api.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly DataContext _dataContext;

        public UsuarioRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _dataContext.usuarios.ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _dataContext.usuarios.FindAsync(id);
        }
    }
}
