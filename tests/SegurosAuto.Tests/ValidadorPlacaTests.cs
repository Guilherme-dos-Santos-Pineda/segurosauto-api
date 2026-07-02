using SegurosAuto.Api.Validation;

namespace SegurosAuto.Tests;

public class ValidadorPlacaTests
{
    [Theory]
    [InlineData("ABC1234")]  // formato antigo
    [InlineData("ABC-1234")] // formato antigo com hífen
    [InlineData("abc1234")]  // minúsculas são normalizadas
    [InlineData("ABC1D23")]  // formato Mercosul
    [InlineData("xyz9a87")]
    public void PlacaValida_DeveSerAceita(string placa) =>
        Assert.True(ValidadorPlaca.EhValida(placa));

    [Theory]
    [InlineData("")]
    [InlineData("AB1234")]    // poucas letras
    [InlineData("ABCD1234")]  // letras demais
    [InlineData("ABC12345")]  // dígitos demais
    [InlineData("1234ABC")]   // ordem invertida
    [InlineData("ABC1DE3")]   // Mercosul malformada
    public void PlacaInvalida_DeveSerRejeitada(string placa) =>
        Assert.False(ValidadorPlaca.EhValida(placa));

    [Fact]
    public void Normalizar_DeveRemoverHifenEConverterParaMaiusculas() =>
        Assert.Equal("ABC1234", ValidadorPlaca.Normalizar("abc-1234"));
}
