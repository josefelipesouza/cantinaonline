using Microsoft.AspNetCore.Identity;

namespace CantinaOnline.Infrastructure.Identity;

// Guarda só o que é de autenticação (e-mail, hash da senha, papéis).
// Os dados de negócio ficam em Usuario (Domain), com o mesmo Id.
public class ApplicationUser : IdentityUser<Guid>
{
}