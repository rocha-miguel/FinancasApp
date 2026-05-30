
namespace FinancasApp.Domain.Entities {
    public abstract class BaseEntity {

        public Guid Id { get; set; } = Guid.NewGuid();

        public DateTime DataCadastro { get; set; } = DateTime.Now;

        public DateTime DataUltimaAlteracao { get; set; }

        public DateTime DataExclusao { get; set; }

        public bool Ativo { get; set; }

        public Guid UsuarioCriacao { get; set; }
    }
}
