using Microsoft.EntityFrameworkCore;
using SegurosAuto.Api.Data;
using SegurosAuto.Api.Domain;
using SegurosAuto.Api.Dtos;
using SegurosAuto.Api.Exceptions;
using SegurosAuto.Api.Validation;

namespace SegurosAuto.Api.Services;

public class ApoliceService : IApoliceService
{
    private const string PrefixoNumero = "SEG";

    private readonly AppDbContext _db;

    public ApoliceService(AppDbContext db)
    {
        _db = db;
    }

    private static DateOnly Hoje => DateOnly.FromDateTime(DateTime.Now);

    public async Task<IReadOnlyList<ApoliceResponse>> ListarAsync()
    {
        var apolices = await _db.Apolices
            .AsNoTracking()
            .OrderByDescending(a => a.Id)
            .ToListAsync();

        return apolices.Select(a => ApoliceResponse.DeEntidade(a, Hoje)).ToList();
    }

    public async Task<ApoliceResponse> ObterPorIdAsync(int id)
    {
        var apolice = await BuscarAsync(id);
        return ApoliceResponse.DeEntidade(apolice, Hoje);
    }

    public async Task<ApoliceResponse> CriarAsync(ApoliceRequest request)
    {
        var (cpfCnpj, placa) = ValidarENormalizar(request);

        var apolice = new Apolice
        {
            Numero = await GerarNumeroAsync(),
            CpfCnpj = cpfCnpj,
            PlacaVeiculo = placa,
            ValorPremio = request.ValorPremio,
            InicioVigencia = request.InicioVigencia!.Value,
            FimVigencia = request.FimVigencia!.Value,
            Status = StatusApolice.Ativa
        };

        _db.Apolices.Add(apolice);
        await _db.SaveChangesAsync();

        return ApoliceResponse.DeEntidade(apolice, Hoje);
    }

    public async Task<ApoliceResponse> AtualizarAsync(int id, ApoliceRequest request)
    {
        var (cpfCnpj, placa) = ValidarENormalizar(request);

        var apolice = await BuscarAsync(id);

        if (apolice.Status == StatusApolice.Cancelada)
            throw new RegraDeNegocioException("Uma apólice cancelada não pode ser alterada.");

        apolice.CpfCnpj = cpfCnpj;
        apolice.PlacaVeiculo = placa;
        apolice.ValorPremio = request.ValorPremio;
        apolice.InicioVigencia = request.InicioVigencia!.Value;
        apolice.FimVigencia = request.FimVigencia!.Value;

        await _db.SaveChangesAsync();

        return ApoliceResponse.DeEntidade(apolice, Hoje);
    }

    public async Task<ApoliceResponse> CancelarAsync(int id)
    {
        var apolice = await BuscarAsync(id);

        var statusAtual = apolice.StatusEfetivo(Hoje);
        if (statusAtual == StatusApolice.Cancelada)
            throw new RegraDeNegocioException("A apólice já está cancelada.");
        if (statusAtual == StatusApolice.Expirada)
            throw new RegraDeNegocioException("Uma apólice expirada não pode ser cancelada.");

        apolice.Status = StatusApolice.Cancelada;
        await _db.SaveChangesAsync();

        return ApoliceResponse.DeEntidade(apolice, Hoje);
    }

    public async Task RemoverAsync(int id)
    {
        var apolice = await BuscarAsync(id);
        _db.Apolices.Remove(apolice);
        await _db.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ApoliceResponse>> ListarVencendoEmAteAsync(int dias = 30)
    {
        // Apólices ativas que vencem nos próximos N dias.
        // O SQLite guarda DateOnly como texto 'YYYY-MM-DD', então date() dá conta da comparação.
        const string sql = """
            SELECT *
            FROM Apolices
            WHERE Status = 'Ativa'
              AND date(FimVigencia) >= date('now', 'localtime')
              AND date(FimVigencia) <= date('now', 'localtime', '+' || {0} || ' days')
            ORDER BY date(FimVigencia)
            """;

        var apolices = await _db.Apolices
            .FromSqlRaw(sql, dias)
            .AsNoTracking()
            .ToListAsync();

        return apolices.Select(a => ApoliceResponse.DeEntidade(a, Hoje)).ToList();
    }

    private async Task<Apolice> BuscarAsync(int id) =>
        await _db.Apolices.FindAsync(id)
        ?? throw new RecursoNaoEncontradoException($"Apólice com id {id} não encontrada.");

    /// <summary>
    /// Gera o próximo número no padrão SEG-YYYY-XXXX, com sequência reiniciada a cada ano.
    /// </summary>
    private async Task<string> GerarNumeroAsync()
    {
        var ano = DateTime.Now.Year;
        var prefixo = $"{PrefixoNumero}-{ano}-";

        // Como o sufixo tem zeros à esquerda, a ordenação alfabética equivale à numérica.
        var ultimoNumero = await _db.Apolices
            .Where(a => a.Numero.StartsWith(prefixo))
            .OrderByDescending(a => a.Numero)
            .Select(a => a.Numero)
            .FirstOrDefaultAsync();

        var proximaSequencia = ultimoNumero is null
            ? 1
            : int.Parse(ultimoNumero[prefixo.Length..]) + 1;

        if (proximaSequencia > 9999)
            throw new RegraDeNegocioException($"Limite de apólices do ano {ano} atingido (9999).");

        return $"{prefixo}{proximaSequencia:D4}";
    }

    private static (string CpfCnpj, string Placa) ValidarENormalizar(ApoliceRequest request)
    {
        if (!ValidadorCpfCnpj.EhValido(request.CpfCnpj))
            throw new RegraDeNegocioException("CPF/CNPJ inválido.");

        if (!ValidadorPlaca.EhValida(request.PlacaVeiculo))
            throw new RegraDeNegocioException(
                "Placa inválida. Use o formato antigo (ABC1234) ou Mercosul (ABC1D23).");

        if (request.ValorPremio <= 0)
            throw new RegraDeNegocioException("O valor do prêmio deve ser maior que zero.");

        if (request.FimVigencia <= request.InicioVigencia)
            throw new RegraDeNegocioException(
                "A data de término da vigência deve ser posterior à data de início.");

        return (ValidadorCpfCnpj.Normalizar(request.CpfCnpj), ValidadorPlaca.Normalizar(request.PlacaVeiculo));
    }
}
