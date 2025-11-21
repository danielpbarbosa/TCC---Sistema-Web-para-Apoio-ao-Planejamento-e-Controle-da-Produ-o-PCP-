namespace LineaPCP.Domain;

public class ListaMateriais
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProdutoId { get; set; }
    public Guid MaterialId { get; set; }
    public decimal QuantidadePorUnidade { get; set; }
}
