using SegurosAuto.Api.Validation;

namespace SegurosAuto.Tests;

public class ValidadorCpfCnpjTests
{
    [Theory]
    [InlineData("529.982.247-25")] // CPF válido com máscara
    [InlineData("52998224725")]    // CPF válido sem máscara
    public void CpfValido_DeveSerAceito(string cpf) =>
        Assert.True(ValidadorCpfCnpj.EhValido(cpf));

    [Theory]
    [InlineData("529.982.247-24")] // dígito verificador errado
    [InlineData("111.111.111-11")] // todos os dígitos iguais
    [InlineData("123.456.789-00")]
    public void CpfInvalido_DeveSerRejeitado(string cpf) =>
        Assert.False(ValidadorCpfCnpj.EhValido(cpf));

    [Theory]
    [InlineData("11.222.333/0001-81")] // CNPJ válido com máscara
    [InlineData("11222333000181")]     // CNPJ válido sem máscara
    public void CnpjValido_DeveSerAceito(string cnpj) =>
        Assert.True(ValidadorCpfCnpj.EhValido(cnpj));

    [Theory]
    [InlineData("11.222.333/0001-80")] // dígito verificador errado
    [InlineData("11111111111111")]     // todos os dígitos iguais
    public void CnpjInvalido_DeveSerRejeitado(string cnpj) =>
        Assert.False(ValidadorCpfCnpj.EhValido(cnpj));

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("123456789012")]  // 12 dígitos: nem CPF nem CNPJ
    [InlineData("abcdefghijk")]
    public void TamanhoInvalido_DeveSerRejeitado(string documento) =>
        Assert.False(ValidadorCpfCnpj.EhValido(documento));

    [Fact]
    public void Normalizar_DeveRemoverMascara() =>
        Assert.Equal("52998224725", ValidadorCpfCnpj.Normalizar("529.982.247-25"));
}
