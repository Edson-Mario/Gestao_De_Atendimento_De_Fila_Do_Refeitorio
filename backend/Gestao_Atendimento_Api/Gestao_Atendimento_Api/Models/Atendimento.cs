using System.ComponentModel.DataAnnotations.Schema;

namespace Gestao_Atendimento_Api.Models
{
    [Table("atendimento")]
    public class Atendimento
    {
        public int Id { get; set; }

        public int SenhaId { get; set; }

        public Senha? Senha { get; set; }

        public int AtendenteId { get; set; }

        public Usuario? Atendente { get; set; }

        public string Guiche { get; set; } = string.Empty;

        public int TempoAtendimento { get; set; }

        public DateTime DataAtendimento { get; set; } = DateTime.UtcNow;
    }
}
