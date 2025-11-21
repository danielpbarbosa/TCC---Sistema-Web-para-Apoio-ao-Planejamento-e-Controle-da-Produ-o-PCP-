namespace LineaPCP.Common.Dtos;

public sealed class MovimentoEntradaDto
{
    public string CodigoMaterial { get; set; } = default!;
    public decimal Quantidade { get; set; }           // >= 0.001
    public string? Motivo { get; set; }
}
