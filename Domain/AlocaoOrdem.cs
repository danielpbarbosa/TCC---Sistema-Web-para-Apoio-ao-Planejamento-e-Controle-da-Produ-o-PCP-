namespace LineaPCP.Domain;

public class AlocacaoOrdem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrdemProducaoId { get; set; }
    public Guid FuncionarioId { get; set; }
    public DateTime AlocadoEm { get; set; } = DateTime.UtcNow;

    // navegação opcional
    public Funcionario? Funcionario { get; set; }
    public OrdemProducao? Ordem { get; set; }
}
