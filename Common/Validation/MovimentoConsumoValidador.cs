using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class MovimentoConsumoValidador : AbstractValidator<MovimentoConsumoDto>
{
    public MovimentoConsumoValidador()
    {
        RuleFor(x => x.CodigoMaterial).NotEmpty().WithMessage("Código do material é obrigatório.");
        RuleFor(x => x.Quantidade).GreaterThan(0.0m).WithMessage("Quantidade deve ser maior que zero.");
        RuleFor(x => x.Motivo).MaximumLength(120);
        RuleFor(x => x.NumeroOP).MaximumLength(40);
    }
}
