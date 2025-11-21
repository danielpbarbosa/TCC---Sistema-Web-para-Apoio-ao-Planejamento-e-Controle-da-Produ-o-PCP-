namespace LineaPCP.Domain;

public class Material
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Codigo { get; set; } = default!;
    public string Descricao { get; set; } = default!;
    public string Unidade { get; set; } = "UN";
    public decimal EstoqueMinimo { get; set; } = 0;   // estoque mínimo para alerta
    public bool Ativo { get; set; } = true;
}