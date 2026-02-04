using Domain.Common;

namespace Domain.Entities.Auth;

public class UserExternalLogin : BaseEntity
{
    public Guid UserId { get; set; }
    public string Provider { get; set; } = string.Empty;
    public string ProviderKey { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
