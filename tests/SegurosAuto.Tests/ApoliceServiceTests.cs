using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SegurosAuto.Api.Data;
using SegurosAuto.Api.Dtos;
using SegurosAuto.Api.Exceptions;
using SegurosAuto.Api.Services;

namespace SegurosAuto.Tests;

/// <summary>
/// Testes do serviço de apólices usando SQLite em memória — o mesmo provedor
/// da aplicação, o que permite exercitar inclusive a consulta SQL nativa.
/// </summary>
public class ApoliceServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;
    private readonly ApoliceService _service;

    public ApoliceServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        _service = new ApoliceService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    private static ApoliceRequest RequestValido(int diasAteVencer = 365) => new()
    {
        CpfCnpj = "529.982.247-25",
        PlacaVeiculo = "ABC1D23",
        ValorPremio = 150.50m,
        InicioVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(diasAteVencer - 366),
        FimVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(diasAteVencer)
    };

    // ---------- Geração do número ----------

    [Fact]
    public async Task Criar_DeveGerarNumeroNoPadraoSegAnoSequencia()
    {
        var apolice = await _service.CriarAsync(RequestValido());

        Assert.Equal($"SEG-{DateTime.Now.Year}-0001", apolice.Numero);
    }

    [Fact]
    public async Task Criar_DeveIncrementarSequenciaACadaApolice()
    {
        await _service.CriarAsync(RequestValido());
        var segunda = await _service.CriarAsync(RequestValido());
        var terceira = await _service.CriarAsync(RequestValido());

        Assert.Equal($"SEG-{DateTime.Now.Year}-0002", segunda.Numero);
        Assert.Equal($"SEG-{DateTime.Now.Year}-0003", terceira.Numero);
    }

    // ---------- Validações de criação ----------

    [Fact]
    public async Task Criar_ComCpfInvalido_DeveLancarExcecao()
    {
        var request = RequestValido();
        request.CpfCnpj = "111.111.111-11";

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => _service.CriarAsync(request));
    }

    [Fact]
    public async Task Criar_ComPlacaInvalida_DeveLancarExcecao()
    {
        var request = RequestValido();
        request.PlacaVeiculo = "ABCD123";

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => _service.CriarAsync(request));
    }

    [Fact]
    public async Task Criar_ComValorPremioZerado_DeveLancarExcecao()
    {
        var request = RequestValido();
        request.ValorPremio = 0m;

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => _service.CriarAsync(request));
    }

    [Fact]
    public async Task Criar_ComFimDeVigenciaAntesDoInicio_DeveLancarExcecao()
    {
        var request = RequestValido();
        request.FimVigencia = request.InicioVigencia!.Value.AddDays(-1);

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => _service.CriarAsync(request));
    }

    [Fact]
    public async Task Criar_DeveNormalizarCpfEPlaca()
    {
        var request = RequestValido();
        request.CpfCnpj = "529.982.247-25";
        request.PlacaVeiculo = "abc-1234";

        var apolice = await _service.CriarAsync(request);

        Assert.Equal("52998224725", apolice.CpfCnpj);
        Assert.Equal("ABC1234", apolice.PlacaVeiculo);
    }

    // ---------- Status ----------

    [Fact]
    public async Task Criar_DeveComecarComStatusAtiva()
    {
        var apolice = await _service.CriarAsync(RequestValido());

        Assert.Equal("Ativa", apolice.Status);
    }

    [Fact]
    public async Task Apolice_ComVigenciaEncerrada_DeveAparecerComoExpirada()
    {
        var request = RequestValido();
        request.InicioVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(-400);
        request.FimVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(-10);

        var criada = await _service.CriarAsync(request);
        var consultada = await _service.ObterPorIdAsync(criada.Id);

        Assert.Equal("Expirada", consultada.Status);
    }

    [Fact]
    public async Task Cancelar_ApoliceAtiva_DeveMudarStatusParaCancelada()
    {
        var criada = await _service.CriarAsync(RequestValido());

        var cancelada = await _service.CancelarAsync(criada.Id);

        Assert.Equal("Cancelada", cancelada.Status);
    }

    [Fact]
    public async Task Cancelar_ApoliceJaCancelada_DeveLancarExcecao()
    {
        var criada = await _service.CriarAsync(RequestValido());
        await _service.CancelarAsync(criada.Id);

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => _service.CancelarAsync(criada.Id));
    }

    [Fact]
    public async Task Cancelar_ApoliceExpirada_DeveLancarExcecao()
    {
        var request = RequestValido();
        request.InicioVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(-400);
        request.FimVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(-10);
        var criada = await _service.CriarAsync(request);

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => _service.CancelarAsync(criada.Id));
    }

    // ---------- Atualização e remoção ----------

    [Fact]
    public async Task Atualizar_DevePersistirNovosDadosSemAlterarNumero()
    {
        var criada = await _service.CriarAsync(RequestValido());

        var request = RequestValido();
        request.PlacaVeiculo = "XYZ9B87";
        request.ValorPremio = 300m;

        var atualizada = await _service.AtualizarAsync(criada.Id, request);

        Assert.Equal(criada.Numero, atualizada.Numero);
        Assert.Equal("XYZ9B87", atualizada.PlacaVeiculo);
        Assert.Equal(300m, atualizada.ValorPremio);
    }

    [Fact]
    public async Task Atualizar_ApoliceCancelada_DeveLancarExcecao()
    {
        var criada = await _service.CriarAsync(RequestValido());
        await _service.CancelarAsync(criada.Id);

        await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => _service.AtualizarAsync(criada.Id, RequestValido()));
    }

    [Fact]
    public async Task Remover_DeveExcluirApolice()
    {
        var criada = await _service.CriarAsync(RequestValido());

        await _service.RemoverAsync(criada.Id);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => _service.ObterPorIdAsync(criada.Id));
    }

    [Fact]
    public async Task ObterPorId_Inexistente_DeveLancarExcecao() =>
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(
            () => _service.ObterPorIdAsync(999));

    // ---------- Consulta: vencimento nos próximos 30 dias ----------

    [Fact]
    public async Task ListarVencendo_DeveRetornarApenasAtivasDentroDaJanela()
    {
        var vencendoEm10Dias = await _service.CriarAsync(RequestValido(diasAteVencer: 10));
        await _service.CriarAsync(RequestValido(diasAteVencer: 60));  // fora da janela

        var canceladaVencendoEm5Dias = await _service.CriarAsync(RequestValido(diasAteVencer: 5));
        await _service.CancelarAsync(canceladaVencendoEm5Dias.Id);    // cancelada não conta

        var resultado = await _service.ListarVencendoEmAteAsync(dias: 30);

        var unica = Assert.Single(resultado);
        Assert.Equal(vencendoEm10Dias.Numero, unica.Numero);
    }

    [Fact]
    public async Task ListarVencendo_DeveIncluirApoliceQueVenceHoje()
    {
        var venceHoje = RequestValido();
        venceHoje.InicioVigencia = DateOnly.FromDateTime(DateTime.Now).AddDays(-365);
        venceHoje.FimVigencia = DateOnly.FromDateTime(DateTime.Now);
        await _service.CriarAsync(venceHoje);

        var resultado = await _service.ListarVencendoEmAteAsync(dias: 30);

        Assert.Single(resultado);
    }

    [Fact]
    public async Task ListarVencendo_DeveOrdenarPelaDataDeVencimento()
    {
        var em20Dias = await _service.CriarAsync(RequestValido(diasAteVencer: 20));
        var em5Dias = await _service.CriarAsync(RequestValido(diasAteVencer: 5));

        var resultado = await _service.ListarVencendoEmAteAsync(dias: 30);

        Assert.Equal(new[] { em5Dias.Numero, em20Dias.Numero },
            resultado.Select(a => a.Numero).ToArray());
    }
}
