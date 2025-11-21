namespace LineaPCP.Common.Dtos;

public sealed class MaterialCriarDto
{
    public string Codigo { get; set; } = default!;
    public string Descricao { get; set; } = default!;
    public string Unidade { get; set; } = "UN";
    public decimal EstoqueMinimo { get; set; } = 0;
    public bool Ativo { get; set; } = true;
}