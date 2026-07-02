using SegurosAuto.Api.Dtos;

namespace SegurosAuto.Api.Services;

public interface IApoliceService
{
    Task<IReadOnlyList<ApoliceResponse>> ListarAsync();
    Task<ApoliceResponse> ObterPorIdAsync(int id);
    Task<ApoliceResponse> CriarAsync(ApoliceRequest request);
    Task<ApoliceResponse> AtualizarAsync(int id, ApoliceRequest request);
    Task<ApoliceResponse> CancelarAsync(int id);
    Task RemoverAsync(int id);

    // Apólices ativas cuja vigência termina nos próximos "dias" dias.
    Task<IReadOnlyList<ApoliceResponse>> ListarVencendoEmAteAsync(int dias = 30);
}
