using FluentValidation;
using LineaPCP.Common.Dtos;

namespace LineaPCP.Common.Validation;

public class FuncionarioCriarValidador : AbstractValidator<FuncionarioCriarDto>
{
    public FuncionarioCriarValidador()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(80);

        RuleFor(x => x.Funcao)
            .NotEmpty().WithMessage("Função é obrigatória.")
            .MaximumLength(60);
    }
}
