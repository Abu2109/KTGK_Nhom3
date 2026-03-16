using Abp.Authorization;
using TOEICWED.Authorization.Roles;
using TOEICWED.Authorization.Users;

namespace TOEICWED.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
