using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class MaterialCriarValidador : AbstractValidator<MaterialCriarDto>
{
    public MaterialCriarValidador()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Código é obrigatório.")
            .MaximumLength(32)
            .Matches("^[A-Za-z0-9_-]+$").WithMessage("Use apenas letras, números, underscore ou hífen.");

        RuleFor(x => x.Descricao)
            .NotEmpty().WithMessage("Descrição é obrigatória.")
            .MaximumLength(160);

        RuleFor(x => x.Unidade)
            .NotEmpty().WithMessage("Unidade é obrigatória.")
            .MaximumLength(8);

        RuleFor(x => x.EstoqueMinimo)
            .GreaterThanOrEqualTo(0).WithMessage("Estoque mínimo deve ser ≥ 0.");
    }
}

