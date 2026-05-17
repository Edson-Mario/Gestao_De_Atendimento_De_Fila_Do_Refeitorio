using Gestao_Atendimento_Api.Models;

namespace Gestao_Atendimento_Api.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetAllAsync();

        //Task<List<Usuario>> GetListAsync();

        Task<Usuario?> GetByIdAsync(int id);

        //Task<Usuario> CreateAsync(Usuario usuario);
    }
}
