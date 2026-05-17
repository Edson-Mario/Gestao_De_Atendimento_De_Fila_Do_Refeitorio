using Gestao_Atendimento_Api.Models;

namespace Gestao_Atendimento_Api.Interfaces
{
    public interface IAtendimentoRepsitory
    {
        Task<IEnumerable<Atendimento>> GetAllAsync();
    }
}
