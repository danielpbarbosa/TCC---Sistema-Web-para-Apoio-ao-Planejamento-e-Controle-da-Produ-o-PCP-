namespace LineaPCP.Common.Dtos;

public sealed class DashboardOrdemStatusDto
{
    public string Status { get; set; } = default!;
    public int Quantidade { get; set; }
}

public sealed class DashboardMaterialCriticoDto
{
    public string Codigo { get; set; } = default!;
    public string Descricao { get; set; } = default!;
    public string Unidade { get; set; } = default!;
    public decimal EstoqueMinimo { get; set; }
    public decimal SaldoAtual { get; set; }
}

public sealed class DashboardResumoDto
{
    public int TotalProdutosAtivos { get; set; }
    public int TotalMateriaisAtivos { get; set; }
    public int TotalOrdens { get; set; }

    public List<DashboardOrdemStatusDto> OrdensPorStatus { get; set; } = new();
    public int MateriaisAbaixoMinimo { get; set; }
    public List<DashboardMaterialCriticoDto> MateriaisCriticos { get; set; } = new();
}
