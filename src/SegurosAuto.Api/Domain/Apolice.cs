namespace SegurosAuto.Api.Domain;

public class Apolice
{
    public int Id { get; set; }

    // Gerado automaticamente no padrão SEG-YYYY-XXXX
    public string Numero { get; set; } = string.Empty;

    public string CpfCnpj { get; set; } = string.Empty;

    public string PlacaVeiculo { get; set; } = string.Empty;

    // Valor mensal pago pelo cliente
    public decimal ValorPremio { get; set; }

    public DateOnly InicioVigencia { get; set; }

    public DateOnly FimVigencia { get; set; }

    public StatusApolice Status { get; set; } = StatusApolice.Ativa;

    public DateTime CriadaEm { get; set; } = DateTime.UtcNow;

    // Uma apólice ativa cuja vigência já terminou é lida como expirada,
    // mesmo que o status gravado ainda seja "Ativa".
    public StatusApolice StatusEfetivo(DateOnly hoje) =>
        Status == StatusApolice.Ativa && FimVigencia < hoje
            ? StatusApolice.Expirada
            : Status;
}
