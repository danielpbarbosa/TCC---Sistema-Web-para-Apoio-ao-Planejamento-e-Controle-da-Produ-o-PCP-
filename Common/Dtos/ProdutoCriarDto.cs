namespace LineaPCP.Common.Dtos;

public sealed class ProdutoCriarDto
{
    public string Codigo { get; set; } = default!;
    public string Nome { get; set; } = default!;
    public string Unidade { get; set; } = "UN";

    public string? Categoria { get; set; }
    public string? Descricao { get; set; }

    public decimal? CustoEstimado { get; set; }
    public decimal? ValorVenda { get; set; }

    public bool Ativo { get; set; } = true;
}
