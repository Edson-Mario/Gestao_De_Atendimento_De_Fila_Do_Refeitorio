using System.ComponentModel.DataAnnotations.Schema;

namespace Gestao_Atendimento_Api.Models
{
    [Table("Senha")]
    public class Senha
    {
        public int Id { get; set; }

        public string NumeroSenha { get; set; } = string.Empty;

        public string TipoSenha { get; set; } = "NORMAL";

        public string Status { get; set; } = "AGUARDANDO";

        public DateTime HorarioEmissao { get; set; } = DateTime.UtcNow;

        public DateTime? HorarioChamada { get; set; }

        public DateTime? HorarioFinalizacao { get; set; }
    }
}
