using CantinaOnline.Application.Exceptions;
using CantinaOnline.Application.Interfaces;
using CantinaOnline.Domain.Entities;

namespace CantinaOnline.Application.Estabelecimentos;

public static class EstabelecimentoAcesso
{
    public static void GarantirDono(this Estabelecimento estabelecimento, ICurrentUser currentUser)
    {
        var idLogado = currentUser.Id
            ?? throw new ForbiddenException("Usuário não identificado.");

        if (estabelecimento.IdAdmin != idLogado)
            throw new ForbiddenException("Você não tem permissão para alterar este estabelecimento.");
    }
}