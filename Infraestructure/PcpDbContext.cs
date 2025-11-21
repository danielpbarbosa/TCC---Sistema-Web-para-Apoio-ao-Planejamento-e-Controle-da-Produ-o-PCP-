using Microsoft.EntityFrameworkCore;
using LineaPCP.Domain;

namespace LineaPCP.Infrastructure;

public class PcpDbContext : DbContext
{
    public PcpDbContext(DbContextOptions<PcpDbContext> options) : base(options) { }

    // ======= DbSets (tabelas) =======
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Material> Materiais => Set<Material>();
    public DbSet<MovimentoEstoque> MovimentosEstoque => Set<MovimentoEstoque>();
    public DbSet<ListaMateriais> ListasMateriais => Set<ListaMateriais>();
    public DbSet<OrdemProducao> OrdensProducao => Set<OrdemProducao>();
    public DbSet<Funcionario> Funcionarios => Set<Funcionario>();
    public DbSet<AlocacaoOrdem> AlocacoesOrdem => Set<AlocacaoOrdem>();


    // ======= Mapeamentos =======
    protected override void OnModelCreating(ModelBuilder b)
    {
       // ---------- Produto ----------
        b.Entity<Produto>(e =>
        {
            e.ToTable("products");

            e.Property(p => p.Codigo)
                .HasColumnName("Code")
                .IsRequired()
                .HasMaxLength(32);

            e.Property(p => p.Nome)
                .HasColumnName("Name")
                .IsRequired()
                .HasMaxLength(120);

            e.Property(p => p.Unidade)
                .HasColumnName("Unit")
                .IsRequired()
                .HasMaxLength(8);

            // novos campos

            e.Property(p => p.Categoria)
                .HasColumnName("Category")
                .HasMaxLength(60);

            e.Property(p => p.Descricao)
                .HasColumnName("Description")
                .HasMaxLength(200);

            e.Property(p => p.CustoEstimado)
                .HasColumnName("EstimatedCost")
                .HasPrecision(18, 3);

            e.Property(p => p.ValorVenda)
                .HasColumnName("SalePrice")
                .HasPrecision(18, 3);

            e.Property(p => p.Ativo)
                .HasColumnName("IsActive")
                .IsRequired();

            e.HasIndex(p => p.Codigo).IsUnique();
        });


        // ---------- Material ----------
        b.Entity<Material>(e =>
        {
            e.ToTable("materials");
            e.Property(x => x.Codigo)
                .HasColumnName("Code")
                .IsRequired()
                .HasMaxLength(32);

            e.Property(x => x.Descricao)
                .HasColumnName("Description")
                .IsRequired()
                .HasMaxLength(160);

            e.Property(x => x.Unidade)
                .HasColumnName("Unit")
                .IsRequired()
                .HasMaxLength(8);

            e.Property(x => x.EstoqueMinimo)
                .HasColumnName("MinStock")
                .HasPrecision(18, 3);

            e.Property(x => x.Ativo)
                .HasColumnName("IsActive")
                .IsRequired();

            e.HasIndex(x => x.Codigo).IsUnique();
        });

        // ---------- MovimentoEstoque ----------
        b.Entity<MovimentoEstoque>(e =>
        {
            e.ToTable("stock_movements");
            e.Property(x => x.Quantidade)
                .HasColumnName("Quantity")
                .HasPrecision(18, 3);

            e.Property(x => x.Motivo)
                .HasColumnName("Reason")
                .HasMaxLength(120);

            e.Property(x => x.NumeroOP)
                .HasColumnName("OpNumber")
                .HasMaxLength(40);

            e.Property(x => x.Em)
                .HasColumnName("At");

            e.Property(x => x.Tipo)
                .HasColumnName("Type");

            e.Property(x => x.MaterialId)
                .HasColumnName("MaterialId");

            e.HasIndex(x => new { x.MaterialId, x.Em });
        });

        // ===== Lista de Materiais (BOM) =====
        b.Entity<ListaMateriais>(e =>
        {
            e.ToTable("listas_materiais");
            e.Property(x => x.QuantidadePorUnidade).HasPrecision(18, 6);
            e.HasIndex(x => new { x.ProdutoId, x.MaterialId }).IsUnique();
        });

        // ===== Ordens de Produção =====
        b.Entity<OrdemProducao>(e =>
        {
            e.ToTable("ordens_producao");
            e.Property(x => x.Numero).IsRequired().HasMaxLength(40);
            e.Property(x => x.Quantidade).HasPrecision(18, 3);
            e.Property(x => x.Observacoes).HasMaxLength(160);
            e.HasIndex(x => x.Numero).IsUnique();

        // Funcionario
        b.Entity<Funcionario>(e =>
        {
            e.ToTable("funcionarios");
            e.Property(x => x.Nome).IsRequired().HasMaxLength(80);
            e.Property(x => x.Funcao).IsRequired().HasMaxLength(60);
            e.HasIndex(x => x.Nome);
        });

        // Alocação de OP
        b.Entity<AlocacaoOrdem>(e =>
        {
            e.ToTable("alocacoes_ordem");
            e.HasIndex(x => new { x.OrdemProducaoId, x.FuncionarioId }).IsUnique();
        });

        });
    }
}


