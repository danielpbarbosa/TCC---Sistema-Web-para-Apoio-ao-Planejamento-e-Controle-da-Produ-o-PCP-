using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class ItemListaMateriaisValidador : AbstractValidator<ItemListaMateriaisDto>
{
    public ItemListaMateriaisValidador()
    {
        RuleFor(x => x.CodigoProduto).NotEmpty().MaximumLength(32);
        RuleFor(x => x.CodigoMaterial).NotEmpty().MaximumLength(32);
        RuleFor(x => x.QuantidadePorUnidade).GreaterThan(0);
    }
}
