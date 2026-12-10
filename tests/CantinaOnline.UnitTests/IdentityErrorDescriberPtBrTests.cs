using CantinaOnline.Infrastructure.Identity;
using FluentAssertions;

namespace CantinaOnline.UnitTests;

public class IdentityErrorDescriberPtBrTests
{
    private readonly IdentityErrorDescriberPtBr _describer = new();

    [Fact]
    public void PasswordTooShort_DeveMencionarOMinimoEmPortugues()
    {
        var erro = _describer.PasswordTooShort(8);

        erro.Description.Should().Contain("8").And.Contain("senha");
    }

    [Fact]
    public void PasswordRequiresDigit_DeveManterOCodigoOriginal()
    {
        var erro = _describer.PasswordRequiresDigit();

        erro.Code.Should().Be("PasswordRequiresDigit");
        erro.Description.Should().Contain("dígito");
    }
}