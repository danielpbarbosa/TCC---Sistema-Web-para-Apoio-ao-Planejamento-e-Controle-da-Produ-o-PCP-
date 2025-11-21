using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class ProdutoCriarValidador : AbstractValidator<ProdutoCriarDto>
{
    public ProdutoCriarValidador()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Código é obrigatório.")
            .MaximumLength(32)
            .Matches("^[A-Za-z0-9_-]+$").WithMessage("Use apenas letras, números, underscore ou hífen.");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(120);

        RuleFor(x => x.Unidade)
            .NotEmpty().WithMessage("Unidade é obrigatória.")
            .MaximumLength(8);

        RuleFor(x => x.CustoEstimado)
            .GreaterThanOrEqualTo(0).When(x => x.CustoEstimado.HasValue)
            .WithMessage("Custo estimado deve ser ≥ 0.");
    }
}
