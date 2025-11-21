using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class MovimentoEntradaValidador : AbstractValidator<MovimentoEntradaDto>
{
    public MovimentoEntradaValidador()
    {
        RuleFor(x => x.CodigoMaterial).NotEmpty().WithMessage("Código do material é obrigatório.");
        RuleFor(x => x.Quantidade).GreaterThan(0.0m).WithMessage("Quantidade deve ser maior que zero.");
        RuleFor(x => x.Motivo).MaximumLength(120);
    }
}
