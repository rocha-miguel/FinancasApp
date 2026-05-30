

using FinancasApp.Domain.Entities;
using FluentValidation;

namespace FinancasApp.Domain.Validations {
    public class ContaValidator : AbstractValidator<Conta> {

        public ContaValidator() {

            RuleFor(c => c.Nome)
                .NotEmpty().WithMessage("O nome da conta é obrigatório.")
                .Length(5, 100).WithMessage("O nome da conta deve ter entre 5 e 100 caracteres.");


        }
    }
}
