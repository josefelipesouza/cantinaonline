namespace CantinaOnline.Application.Interfaces;

public interface ICurrentUser
{
    /// <summary>Id do usuário logado (claim "sub"), ou null se não autenticado.</summary>
    Guid? Id { get; }
}