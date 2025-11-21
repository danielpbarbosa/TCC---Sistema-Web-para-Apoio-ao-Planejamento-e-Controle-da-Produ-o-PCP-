using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class AlocarFuncionarioValidador : AbstractValidator<AlocarFuncionarioDto>
{
    public AlocarFuncionarioValidador()
    {
        RuleFor(x => x.NumeroOP)
            .NotEmpty().WithMessage("Número da OP é obrigatório.");

        RuleFor(x => x.FuncionarioId)
            .NotEmpty().WithMessage("Funcionário é obrigatório.");
    }
}
