using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class OrdemProducaoCriarValidador : AbstractValidator<OrdemProducaoCriarDto>
{
    public OrdemProducaoCriarValidador()
    {
        RuleFor(x => x.Numero).NotEmpty().MaximumLength(40);
        RuleFor(x => x.CodigoProduto).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Quantidade).GreaterThan(0);
        RuleFor(x => x.Observacoes).MaximumLength(160);
    }
}
