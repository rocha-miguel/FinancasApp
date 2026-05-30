

using FinancasApp.Domain.Enums;

namespace FinancasApp.Domain.Entities {
    public class Conta : BaseEntity {

        public string Nome { get; set; } = string.Empty;

        public DateOnly Data { get; set; }

        public double Valor { get; set; } = 0;

        public TipoConta TipoConta { get; set; }

        public bool Pago { get; set; } = false;

        public Guid CategoriaId { get; set; }


    }
}
