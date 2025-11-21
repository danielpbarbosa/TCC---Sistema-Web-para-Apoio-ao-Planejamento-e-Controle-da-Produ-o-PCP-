namespace LineaPCP.Domain;

public enum TipoMovimentoEstoque
{
    Entrada = 1,      // entrada/ajuste+
    Consumo = 2       // consumo por OP/saída
}

public class MovimentoEstoque
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MaterialId { get; set; }
    public TipoMovimentoEstoque Tipo { get; set; }
    public decimal Quantidade { get; set; }           // ex.: 10.500
    public DateTime Em { get; set; } = DateTime.UtcNow;
    public string? Motivo { get; set; }               // nota, ajuste, OP, etc.
    public string? NumeroOP { get; set; }             
}
