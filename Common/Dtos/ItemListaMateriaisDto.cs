namespace LineaPCP.Common.Dtos;

public sealed class ItemListaMateriaisDto
{
    public string CodigoProduto { get; set; } = default!;
    public string CodigoMaterial { get; set; } = default!;
    public decimal QuantidadePorUnidade { get; set; }
}
