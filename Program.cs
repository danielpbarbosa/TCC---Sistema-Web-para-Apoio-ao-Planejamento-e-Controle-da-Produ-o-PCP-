using Microsoft.EntityFrameworkCore;
using Serilog;
using LineaPCP.Infrastructure;
using LineaPCP.Domain;
using LineaPCP.Common.Dtos;
using LineaPCP.Common.Validation;
using FluentValidation;
using FluentValidation.AspNetCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// ==== Serilog ====
builder.Host.UseSerilog((ctx, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console());

// ==== Banco de dados (MySQL) ====
builder.Services.AddDbContext<PcpDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("Default");
    opt.UseMySql(cs, ServerVersion.AutoDetect(cs));
});

// ==== Swagger ====
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ==== FluentValidation ====
builder.Services.AddFluentValidationAutoValidation();

// registro manual dos validadores em PT
builder.Services.AddScoped<IValidator<ProdutoCriarDto>, ProdutoCriarValidador>();
builder.Services.AddScoped<IValidator<MaterialCriarDto>, MaterialCriarValidador>();
builder.Services.AddScoped<IValidator<MovimentoEntradaDto>, MovimentoEntradaValidador>();
builder.Services.AddScoped<IValidator<MovimentoConsumoDto>, MovimentoConsumoValidador>();
builder.Services.AddScoped<IValidator<ItemListaMateriaisDto>, ItemListaMateriaisValidador>();
builder.Services.AddScoped<IValidator<OrdemProducaoCriarDto>, OrdemProducaoCriarValidador>();
builder.Services.AddScoped<IValidator<FuncionarioCriarDto>, FuncionarioCriarValidador>();
builder.Services.AddScoped<IValidator<AlocarFuncionarioDto>, AlocarFuncionarioValidador>();


var app = builder.Build();

app.UseSerilogRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/health", () => Results.Ok(new { ok = true, at = DateTime.UtcNow }));

// ==================================================================
// ======================== ENDPOINTS ===============================
// ==================================================================

// ===== Produtos =====
app.MapPost("/api/produtos", async (
    ProdutoCriarDto dto,
    PcpDbContext db,
    IValidator<ProdutoCriarDto> validador) =>
{
    var resultado = await validador.ValidateAsync(dto);
    if (!resultado.IsValid)
        return Results.ValidationProblem(resultado.ToDictionary());

    var existe = await db.Produtos.AnyAsync(p => p.Codigo == dto.Codigo);
    if (existe) 
        return Results.Conflict(new { mensagem = "Já existe produto com este código." });

    var entidade = new Produto
    {
        Codigo        = dto.Codigo.Trim(),
        Nome          = dto.Nome.Trim(),
        Unidade       = dto.Unidade.Trim(),
        Categoria     = dto.Categoria?.Trim(),
        Descricao     = dto.Descricao?.Trim(),
        CustoEstimado = dto.CustoEstimado,
        ValorVenda    = dto.ValorVenda,
        Ativo         = dto.Ativo
    };

    db.Produtos.Add(entidade);
    await db.SaveChangesAsync();

    return Results.Created($"/api/produtos/{entidade.Id}", entidade);
});

app.MapGet("/api/produtos", async (string? busca, PcpDbContext db) =>
{
    var q = db.Produtos.AsQueryable().Where(p => p.Ativo);
    if (!string.IsNullOrWhiteSpace(busca))
        q = q.Where(p => p.Codigo.Contains(busca) || p.Nome.Contains(busca));

    var lista = await q.OrderBy(p => p.Nome).Take(100).ToListAsync();
    return Results.Ok(lista);
});

// ===== Materiais =====
app.MapPost("/api/materiais", async (MaterialCriarDto dto, PcpDbContext db, IValidator<MaterialCriarDto> validador) =>
{
    var v = await validador.ValidateAsync(dto);
    if (!v.IsValid) return Results.ValidationProblem(v.ToDictionary());

    var existe = await db.Materiais.AnyAsync(m => m.Codigo == dto.Codigo);
    if (existe) return Results.Conflict(new { mensagem = "Já existe material com este código." });

    var entidade = new Material
    {
        Codigo = dto.Codigo.Trim(),
        Descricao = dto.Descricao.Trim(),
        Unidade = dto.Unidade.Trim(),
        EstoqueMinimo = dto.EstoqueMinimo,
        Ativo = dto.Ativo
    };
    db.Materiais.Add(entidade);
    await db.SaveChangesAsync();

    return Results.Created($"/api/materiais/{entidade.Id}", entidade);
});

app.MapGet("/api/materiais", async (string? busca, bool? abaixoMin, PcpDbContext db) =>
{
    var q = db.Materiais.AsQueryable().Where(m => m.Ativo);
    if (!string.IsNullOrWhiteSpace(busca))
        q = q.Where(m => m.Codigo.Contains(busca) || m.Descricao.Contains(busca));

    var mats = await q.OrderBy(m => m.Codigo).Take(200).ToListAsync();
    var ids = mats.Select(m => m.Id).ToList();
    var movs = await db.MovimentosEstoque.Where(s => ids.Contains(s.MaterialId)).ToListAsync();

    var resultado = mats.Select(m =>
    {
        var saldo = movs.Where(s => s.MaterialId == m.Id)
            .Sum(s => s.Tipo == TipoMovimentoEstoque.Entrada ? s.Quantidade : -s.Quantidade);
        return new
        {
            m.Id,
            m.Codigo,
            m.Descricao,
            m.Unidade,
            m.EstoqueMinimo,
            Saldo = saldo,
            AbaixoMin = saldo < m.EstoqueMinimo
        };
    });

    if (abaixoMin == true)
        resultado = resultado.Where(x => x.AbaixoMin);

    return Results.Ok(resultado);
});

// helper
static async Task<decimal> ObterSaldoAsync(Guid materialId, PcpDbContext db)
{
    var sum = await db.MovimentosEstoque
        .Where(s => s.MaterialId == materialId)
        .SumAsync(s => s.Tipo == TipoMovimentoEstoque.Entrada ? s.Quantidade : -s.Quantidade);
    return sum;
}

// ===== Entradas =====
app.MapPost("/api/estoque/entrada", async (MovimentoEntradaDto dto, PcpDbContext db, IValidator<MovimentoEntradaDto> validador) =>
{
    var v = await validador.ValidateAsync(dto);
    if (!v.IsValid) return Results.ValidationProblem(v.ToDictionary());

    var mat = await db.Materiais.FirstOrDefaultAsync(m => m.Codigo == dto.CodigoMaterial && m.Ativo);
    if (mat is null) return Results.NotFound(new { mensagem = "Material não encontrado ou inativo." });

    db.MovimentosEstoque.Add(new MovimentoEstoque
    {
        MaterialId = mat.Id,
        Tipo = TipoMovimentoEstoque.Entrada,
        Quantidade = decimal.Round(dto.Quantidade, 3),
        Motivo = dto.Motivo
    });

    await db.SaveChangesAsync();
    var saldo = await ObterSaldoAsync(mat.Id, db);
    return Results.Ok(new { mat.Codigo, saldo });
});

// ===== Consumo =====
app.MapPost("/api/estoque/consumo", async (MovimentoConsumoDto dto, PcpDbContext db, IValidator<MovimentoConsumoDto> validador) =>
{
    var v = await validador.ValidateAsync(dto);
    if (!v.IsValid) return Results.ValidationProblem(v.ToDictionary());

    var mat = await db.Materiais.FirstOrDefaultAsync(m => m.Codigo == dto.CodigoMaterial && m.Ativo);
    if (mat is null) return Results.NotFound(new { mensagem = "Material não encontrado ou inativo." });

    var saldo = await ObterSaldoAsync(mat.Id, db);
    if (saldo - dto.Quantidade < 0)
        return Results.BadRequest(new { mensagem = $"Saldo insuficiente. Saldo atual: {saldo:F3} {mat.Unidade}" });

    db.MovimentosEstoque.Add(new MovimentoEstoque
    {
        MaterialId = mat.Id,
        Tipo = TipoMovimentoEstoque.Consumo,
        Quantidade = decimal.Round(dto.Quantidade, 3),
        Motivo = dto.Motivo,
        NumeroOP = dto.NumeroOP
    });

    await db.SaveChangesAsync();
    var novoSaldo = await ObterSaldoAsync(mat.Id, db);
    return Results.Ok(new { mat.Codigo, saldo = novoSaldo });
});

// ===== Saldo por material =====
app.MapGet("/api/estoque/saldo/{codigoMaterial}", async (string codigoMaterial, PcpDbContext db) =>
{
    var mat = await db.Materiais.FirstOrDefaultAsync(m => m.Codigo == codigoMaterial && m.Ativo);
    if (mat is null) return Results.NotFound(new { mensagem = "Material não encontrado ou inativo." });
    var saldo = await ObterSaldoAsync(mat.Id, db);
    return Results.Ok(new
    {
        mat.Codigo,
        saldo,
        mat.Unidade,
        mat.EstoqueMinimo,
        abaixoMin = saldo < mat.EstoqueMinimo
    });
});
// ===== Lista de Materiais (BOM) =====
app.MapPost("/api/lista-materiais", async (
    ItemListaMateriaisDto dto, PcpDbContext db, IValidator<ItemListaMateriaisDto> validador) =>
{
    var v = await validador.ValidateAsync(dto);
    if (!v.IsValid) return Results.ValidationProblem(v.ToDictionary());

    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Codigo == dto.CodigoProduto && p.Ativo);
    if (produto is null) return Results.NotFound(new { mensagem = "Produto não encontrado ou inativo." });

    var material = await db.Materiais.FirstOrDefaultAsync(m => m.Codigo == dto.CodigoMaterial && m.Ativo);
    if (material is null) return Results.NotFound(new { mensagem = "Material não encontrado ou inativo." });

    var existe = await db.ListasMateriais.AnyAsync(b => b.ProdutoId == produto.Id && b.MaterialId == material.Id);
    if (existe) return Results.Conflict(new { mensagem = "Material já está vinculado a este produto." });

    db.ListasMateriais.Add(new ListaMateriais
    {
        ProdutoId = produto.Id,
        MaterialId = material.Id,
        QuantidadePorUnidade = decimal.Round(dto.QuantidadePorUnidade, 6)
    });
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        dto.CodigoProduto,
        dto.CodigoMaterial,
        dto.QuantidadePorUnidade
    });
});

// ===== Criação de Ordem de Produção =====
app.MapPost("/api/ordens-producao", async (
    OrdemProducaoCriarDto dto, PcpDbContext db, IValidator<OrdemProducaoCriarDto> validador) =>
{
    var v = await validador.ValidateAsync(dto);
    if (!v.IsValid) return Results.ValidationProblem(v.ToDictionary());

    var produto = await db.Produtos.FirstOrDefaultAsync(p => p.Codigo == dto.CodigoProduto && p.Ativo);
    if (produto is null) return Results.NotFound(new { mensagem = "Produto não encontrado ou inativo." });

    var duplicada = await db.OrdensProducao.AnyAsync(x => x.Numero == dto.Numero);
    if (duplicada) return Results.Conflict(new { mensagem = "Já existe uma ordem com esse número." });

    var ordem = new OrdemProducao
    {
        Numero = dto.Numero.Trim(),
        ProdutoId = produto.Id,
        Quantidade = decimal.Round(dto.Quantidade, 3),
        Observacoes = dto.Observacoes
    };

    db.OrdensProducao.Add(ordem);
    await db.SaveChangesAsync();

    return Results.Created($"/api/ordens-producao/{ordem.Numero}", new
    {
        ordem.Numero,
        dto.CodigoProduto,
        ordem.Quantidade,
        ordem.Status
    });
});

// ===== Baixar materiais de uma OP =====
app.MapPost("/api/ordens-producao/{numero}/baixar", async (string numero, PcpDbContext db) =>
{
    var ordem = await db.OrdensProducao.FirstOrDefaultAsync(x => x.Numero == numero);
    if (ordem is null) return Results.NotFound(new { mensagem = "Ordem de produção não encontrada." });

    if (ordem.Status != StatusOrdemProducao.Planejada &&
        ordem.Status != StatusOrdemProducao.Liberada)
        return Results.BadRequest(new { mensagem = "A ordem precisa estar Planejada ou Liberada para baixar materiais." });

    var itens = await db.ListasMateriais.Where(b => b.ProdutoId == ordem.ProdutoId).ToListAsync();
    if (itens.Count == 0)
        return Results.BadRequest(new { mensagem = "Produto não possui lista de materiais cadastrada." });

    var idsMateriais = itens.Select(i => i.MaterialId).ToList();
    var materiais = await db.Materiais.Where(m => idsMateriais.Contains(m.Id)).ToListAsync();

    // Verifica saldo de cada material
    foreach (var i in itens)
    {
        var mat = materiais.First(m => m.Id == i.MaterialId);
        var necessidade = decimal.Round(i.QuantidadePorUnidade * ordem.Quantidade, 3);

        var saldo = await db.MovimentosEstoque
            .Where(s => s.MaterialId == mat.Id)
            .SumAsync(s => s.Tipo == TipoMovimentoEstoque.Entrada ? s.Quantidade : -s.Quantidade);

        if (saldo - necessidade < 0)
            return Results.BadRequest(new
            {
                mensagem = $"Saldo insuficiente de {mat.Codigo}. Necessário {necessidade:F3} {mat.Unidade}, saldo {saldo:F3}."
            });
    }

    // Efetua as baixas
    foreach (var i in itens)
    {
        var mat = materiais.First(m => m.Id == i.MaterialId);
        var qtd = decimal.Round(i.QuantidadePorUnidade * ordem.Quantidade, 3);

        db.MovimentosEstoque.Add(new MovimentoEstoque
        {
            MaterialId = mat.Id,
            Tipo = TipoMovimentoEstoque.Consumo,
            Quantidade = qtd,
            Motivo = "Baixa automática por OP",
            NumeroOP = ordem.Numero
        });
    }

    ordem.Status = StatusOrdemProducao.MateriaisBaixados;
    ordem.MateriaisBaixadosEm = DateTime.UtcNow;

    await db.SaveChangesAsync();
    return Results.Ok(new { ordem.Numero, ordem.Status });
});

// ===== Finalizar OP =====
app.MapPost("/api/ordens-producao/{numero}/finalizar", async (string numero, PcpDbContext db) =>
{
    var ordem = await db.OrdensProducao.FirstOrDefaultAsync(x => x.Numero == numero);
    if (ordem is null) return Results.NotFound(new { mensagem = "Ordem de produção não encontrada." });

    if (ordem.Status != StatusOrdemProducao.MateriaisBaixados)
        return Results.BadRequest(new { mensagem = "A ordem só pode ser finalizada após a baixa dos materiais." });

    ordem.Status = StatusOrdemProducao.Finalizada;
    ordem.FinalizadaEm = DateTime.UtcNow;

    await db.SaveChangesAsync();
    return Results.Ok(new { ordem.Numero, ordem.Status });
});

app.MapGet("/api/dashboard", async (
    PcpDbContext db,
    string? status,
    bool? abaixoMinimo) =>
{
    // ===== contagens simples =====
    var totalProdutosAtivos  = await db.Produtos.CountAsync(p => p.Ativo);
    var totalMateriaisAtivos = await db.Materiais.CountAsync(m => m.Ativo);

    // ===== ORDENS POR STATUS (com filtro opcional) =====
    IQueryable<OrdemProducao> queryOrdens = db.OrdensProducao;

    if (!string.IsNullOrWhiteSpace(status) &&
        Enum.TryParse<StatusOrdemProducao>(status, true, out var st))
    {
        queryOrdens = queryOrdens.Where(o => o.Status == st);
    }

    var totalOrdensFiltradas = await queryOrdens.CountAsync();

    var ordensPorStatus = await queryOrdens
        .GroupBy(o => o.Status)
        .Select(g => new DashboardOrdemStatusDto
        {
            Status     = g.Key.ToString(),
            Quantidade = g.Count()
        })
        .ToListAsync();

    // ===== SALDOS E MATERIAIS CRÍTICOS =====
    var materiais = await db.Materiais
        .Where(m => m.Ativo)
        .ToListAsync();

    var idsMateriais = materiais.Select(m => m.Id).ToList();

    var movimentos = await db.MovimentosEstoque
        .Where(me => idsMateriais.Contains(me.MaterialId))
        .ToListAsync();

    var materiaisComSaldo = materiais
        .Select(m =>
        {
            var saldo = movimentos
                .Where(me => me.MaterialId == m.Id)
                .Sum(me => me.Tipo == TipoMovimentoEstoque.Entrada
                    ? me.Quantidade
                    : -me.Quantidade);

            return new
            {
                Material = m,
                Saldo = saldo
            };
        })
        .ToList();

    var totalAbaixoMinimo = materiaisComSaldo
        .Count(x => x.Saldo < x.Material.EstoqueMinimo);

    IEnumerable<dynamic> queryMateriais = materiaisComSaldo;

    if (abaixoMinimo == true)
    {
        queryMateriais = queryMateriais
            .Where(x => x.Saldo < x.Material.EstoqueMinimo);
    }
    else if (abaixoMinimo == false)
    {
        queryMateriais = queryMateriais
            .Where(x => x.Saldo >= x.Material.EstoqueMinimo);
    }
    else
    {
        queryMateriais = queryMateriais
            .Where(x => x.Saldo < x.Material.EstoqueMinimo);
    }

    queryMateriais = queryMateriais
        .OrderBy(x => x.Saldo - x.Material.EstoqueMinimo);

    if (abaixoMinimo is null)
        queryMateriais = queryMateriais.Take(5);

    var criticos = queryMateriais
        .Select(x => new DashboardMaterialCriticoDto
        {
            Codigo        = x.Material.Codigo,
            Descricao     = x.Material.Descricao,
            Unidade       = x.Material.Unidade,
            EstoqueMinimo = x.Material.EstoqueMinimo,
            SaldoAtual    = x.Saldo
        })
        .ToList();

    var resumo = new DashboardResumoDto
    {
        TotalProdutosAtivos   = totalProdutosAtivos,
        TotalMateriaisAtivos  = totalMateriaisAtivos,
        TotalOrdens           = totalOrdensFiltradas,
        OrdensPorStatus       = ordensPorStatus,
        MateriaisAbaixoMinimo = totalAbaixoMinimo,
        MateriaisCriticos     = criticos
    };

    return Results.Ok(resumo);
});
app.MapPost("/api/funcionarios", async (
    FuncionarioCriarDto dto,
    PcpDbContext db,
    IValidator<FuncionarioCriarDto> v) =>
{
    var r = await v.ValidateAsync(dto);
    if (!r.IsValid) return Results.ValidationProblem(r.ToDictionary());

    var f = new Funcionario
    {
        Nome = dto.Nome.Trim(),
        Funcao = dto.Funcao.Trim()
    };

    db.Funcionarios.Add(f);
    await db.SaveChangesAsync();

    return Results.Created($"/api/funcionarios/{f.Id}", f);
});
app.MapGet("/api/funcionarios", async (PcpDbContext db) =>
{
    var list = await db.Funcionarios
        .Where(f => f.Ativo)
        .OrderBy(f => f.Nome)
        .ToListAsync();

    return Results.Ok(list);
});
app.MapPost("/api/mao-obra/alocar", async (
    AlocarFuncionarioDto dto,
    PcpDbContext db,
    IValidator<AlocarFuncionarioDto> v) =>
{
    var r = await v.ValidateAsync(dto);
    if (!r.IsValid) return Results.ValidationProblem(r.ToDictionary());

    var op = await db.OrdensProducao.FirstOrDefaultAsync(o => o.Numero == dto.NumeroOP);
    if (op is null) return Results.NotFound(new { mensagem = "OP não encontrada." });

    var fun = await db.Funcionarios.FindAsync(dto.FuncionarioId);
    if (fun is null || !fun.Ativo)
        return Results.NotFound(new { mensagem = "Funcionário não encontrado/ativo." });

    var existe = await db.AlocacoesOrdem
        .AnyAsync(a => a.OrdemProducaoId == op.Id && a.FuncionarioId == fun.Id);

    if (existe)
        return Results.Conflict(new { mensagem = "Funcionário já alocado nesta OP." });

    db.AlocacoesOrdem.Add(new AlocacaoOrdem
    {
        OrdemProducaoId = op.Id,
        FuncionarioId = fun.Id
    });

    await db.SaveChangesAsync();

    return Results.Ok(new { mensagem = "Funcionário alocado com sucesso." });
});
app.MapGet("/api/mao-obra/{numero}", async (string numero, PcpDbContext db) =>
{
    var op = await db.OrdensProducao
        .FirstOrDefaultAsync(o => o.Numero == numero);

    if (op is null) return Results.NotFound(new { mensagem = "OP não encontrada." });

    var alocacoes = await db.AlocacoesOrdem
        .Where(a => a.OrdemProducaoId == op.Id)
        .Include(a => a.Funcionario)
        .ToListAsync();

    var resultado = alocacoes.Select(a => new
    {
        a.Id,
        a.AlocadoEm,
        Funcionario = new { a.Funcionario!.Id, a.Funcionario.Nome, a.Funcionario.Funcao }
    });

    return Results.Ok(resultado);
});
app.MapGet("/api/erp/export", async (PcpDbContext db) =>
{
    var produtos = await db.Produtos.ToListAsync();
    var materiais = await db.Materiais.ToListAsync();
    var ordens    = await db.OrdensProducao.ToListAsync();

    var payload = new
    {
        exportadoEm = DateTime.UtcNow,
        produtos,
        materiais,
        ordens
    };

    return Results.Ok(payload);
})
.WithSummary("Exporta dados para integração com ERP")
.WithDescription("Simula integração exportando produtos, materiais e ordens em formato JSON estruturado.");

app.MapPost("/api/erp/import", async (ImportacaoErpDto dto, PcpDbContext db) =>
{
    if (dto.Produtos != null)
    {
        foreach (var p in dto.Produtos)
        {
            var existe = await db.Produtos.FirstOrDefaultAsync(x => x.Codigo == p.Codigo);
            if (existe == null)
                db.Produtos.Add(p); // cadastra novo
        }
    }

    if (dto.Materiais != null)
    {
        foreach (var m in dto.Materiais)
        {
            var existe = await db.Materiais.FirstOrDefaultAsync(x => x.Codigo == m.Codigo);
            if (existe == null)
                db.Materiais.Add(m);
        }
    }

    await db.SaveChangesAsync();

    return Results.Ok(new { mensagem = "Importação concluída com sucesso." });
})
.WithSummary("Importa dados enviados por um ERP externo")
.WithDescription("Integração simulada para registro de produtos e materiais enviados pelo ERP.");



app.Run();
