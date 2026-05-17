using Gestao_Atendimento_Api.Data;
using Gestao_Atendimento_Api.Interfaces;
using Gestao_Atendimento_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestao_Atendimento_Api.Repositories
{
    public class SenhaRepository : ISenhaRepository
    {
        private readonly DataContext _dataContext;
        public SenhaRepository(DataContext dataContext) { 
            _dataContext = dataContext;
        }

        public async Task<IEnumerable<Senha>> GetAllAsync()
        {
            return await _dataContext.senhas.ToListAsync();
        }
    }
}
