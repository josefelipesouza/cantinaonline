using CantinaOnline.Application.Estabelecimentos.Commands.CriarEstabelecimento;
using CantinaOnline.Domain.Entities;
using CantinaOnline.Domain.ValueObjects;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class CnpjValidadorTests
{
    [Theory]
    [InlineData("12.345.678/0001-95")]
    [InlineData("12345678000195")]
    [InlineData("11.222.333/0001-81")]
    [InlineData("11444777000161")]
    public void EhValido_CnpjCorreto_DeveRetornarTrue(string cnpj)
        => CnpjValidador.EhValido(cnpj).Should().BeTrue();

    [Theory]
    [InlineData("")]
    [InlineData("123")]
    [InlineData("12345678000196")]   // 14 dígitos, mas o dígito verificador está errado
    [InlineData("11111111111111")]
    [InlineData("00000000000000")]
    [InlineData("abc")]
    public void EhValido_CnpjIncorreto_DeveRetornarFalse(string cnpj)
        => CnpjValidador.EhValido(cnpj).Should().BeFalse();

    [Fact]
    public void Validator_CnpjComDigitoErrado_DeveSerInvalido()
    {
        var resultado = new CriarEstabelecimentoCommandValidator().Validate(
            new CriarEstabelecimentoCommand("Cantina", "12345678000196", "SP", "Franca", -20.5, -47.4));

        resultado.IsValid.Should().BeFalse();
        resultado.Errors.Should().Contain(e => e.ErrorMessage == "CNPJ inválido.");
    }

    [Fact]
    public void Estabelecimento_CnpjComDigitoErrado_DeveLancarExcecao()
    {
        var act = () => new Estabelecimento(
            Guid.NewGuid(), "Cantina", "12345678000196", new Endereco("SP", "Franca", -20.5, -47.4));

        act.Should().Throw<ArgumentException>();
    }
}