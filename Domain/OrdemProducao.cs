namespace LineaPCP.Domain;

public enum StatusOrdemProducao
{
    Planejada = 1,
    Liberada = 2,
    MateriaisBaixados = 3,
    Finalizada = 4,
    Cancelada = 9
}

public class OrdemProducao
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Numero { get; set; } = default!;
    public Guid ProdutoId { get; set; }
    public decimal Quantidade { get; set; }
    public StatusOrdemProducao Status { get; set; } = StatusOrdemProducao.Planejada;
    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    public DateTime? LiberadaEm { get; set; }
    public DateTime? MateriaisBaixadosEm { get; set; }
    public DateTime? FinalizadaEm { get; set; }
    public string? Observacoes { get; set; }
}
