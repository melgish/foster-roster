using Microsoft.AspNetCore.Identity;

namespace FosterRoster.Features.Account;

[UsedImplicitly]
public sealed class ApplicationUserRole : IdentityUserRole<int>
{
    public ApplicationUser User { get; [UsedImplicitly] init; } = null!;
    public ApplicationRole Role { get; [UsedImplicitly] init; } = null!;
}
