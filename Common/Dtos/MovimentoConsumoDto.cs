namespace LineaPCP.Common.Dtos;

public sealed class MovimentoConsumoDto
{
    public string CodigoMaterial { get; set; } = default!;
    public decimal Quantidade { get; set; }           // >= 0.001
    public string? Motivo { get; set; }
    public string? NumeroOP { get; set; }
}
