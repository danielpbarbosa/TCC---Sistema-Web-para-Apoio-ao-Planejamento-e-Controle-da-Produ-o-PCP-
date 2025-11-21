namespace LineaPCP.Domain;

public class Produto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Codigo { get; set; } = default!;
    public string Nome { get; set; } = default!;
    public string Unidade { get; set; } = "UN";
    
    // Campos comerciais / de gestão
    public string? Categoria { get; set; }
    public string? Descricao { get; set; }
    public decimal? CustoEstimado { get; set; }
    public decimal? ValorVenda { get; set; }

    public bool Ativo { get; set; } = true;
}
