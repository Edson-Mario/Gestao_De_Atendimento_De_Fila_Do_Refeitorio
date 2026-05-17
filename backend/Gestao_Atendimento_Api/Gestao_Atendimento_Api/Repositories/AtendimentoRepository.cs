using Gestao_Atendimento_Api.Data;
using Gestao_Atendimento_Api.Interfaces;
using Gestao_Atendimento_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Gestao_Atendimento_Api.Repositories
{
    public class AtendimentoRepository : IAtendimentoRepsitory
    {
        private readonly DataContext _dataContext;
        public AtendimentoRepository(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public async Task<IEnumerable<Atendimento>> GetAllAsync()
        {
            return await _dataContext.atendimentos.ToListAsync();
        }
    }
}
