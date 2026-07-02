using SegurosAuto.Api.Domain;

namespace SegurosAuto.Api.Dtos;

/// <summary>
/// Representação de uma apólice retornada pela API.
/// </summary>
public record ApoliceResponse(
    int Id,
    string Numero,
    string CpfCnpj,
    string PlacaVeiculo,
    decimal ValorPremio,
    DateOnly InicioVigencia,
    DateOnly FimVigencia,
    string Status,
    DateTime CriadaEm)
{
    public static ApoliceResponse DeEntidade(Apolice apolice, DateOnly hoje) => new(
        apolice.Id,
        apolice.Numero,
        apolice.CpfCnpj,
        apolice.PlacaVeiculo,
        apolice.ValorPremio,
        apolice.InicioVigencia,
        apolice.FimVigencia,
        apolice.StatusEfetivo(hoje).ToString(),
        apolice.CriadaEm);
}
