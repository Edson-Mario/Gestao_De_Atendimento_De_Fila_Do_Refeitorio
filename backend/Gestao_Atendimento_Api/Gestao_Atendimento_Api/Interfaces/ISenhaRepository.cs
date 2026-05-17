using Gestao_Atendimento_Api.Models;

namespace Gestao_Atendimento_Api.Interfaces
{
    public interface ISenhaRepository
    {
        Task<IEnumerable<Senha>> GetAllAsync();

    }
}
