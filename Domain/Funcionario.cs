namespace LineaPCP.Domain;

public class Funcionario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = default!;
    public string Funcao { get; set; } = default!;
    public bool Ativo { get; set; } = true;
}
