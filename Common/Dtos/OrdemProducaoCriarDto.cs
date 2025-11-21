namespace LineaPCP.Common.Dtos;

public sealed class OrdemProducaoCriarDto
{
    public string Numero { get; set; } = default!;
    public string CodigoProduto { get; set; } = default!;
    public decimal Quantidade { get; set; }
    public string? Observacoes { get; set; }
}
