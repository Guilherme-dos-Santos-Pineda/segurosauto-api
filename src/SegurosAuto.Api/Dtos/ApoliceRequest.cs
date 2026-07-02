using System.ComponentModel.DataAnnotations;

namespace SegurosAuto.Api.Dtos;

/// <summary>
/// Dados enviados pelo cliente para criar ou atualizar uma apólice.
/// O número da apólice não é informado: ele é gerado pela aplicação.
/// </summary>
public class ApoliceRequest
{
    [Required(ErrorMessage = "O CPF/CNPJ do segurado é obrigatório.")]
    public string CpfCnpj { get; set; } = string.Empty;

    [Required(ErrorMessage = "A placa do veículo é obrigatória.")]
    public string PlacaVeiculo { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor do prêmio deve ser maior que zero.")]
    public decimal ValorPremio { get; set; }

    [Required(ErrorMessage = "A data de início da vigência é obrigatória.")]
    public DateOnly? InicioVigencia { get; set; }

    [Required(ErrorMessage = "A data de término da vigência é obrigatória.")]
    public DateOnly? FimVigencia { get; set; }
}
