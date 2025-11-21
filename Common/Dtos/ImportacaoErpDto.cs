using LineaPCP.Domain;
namespace LineaPCP.Common.Dtos;

public class ImportacaoErpDto
{
    public List<Produto>? Produtos { get; set; }
    public List<Material>? Materiais { get; set; }
}