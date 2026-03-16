using TOEICWED.Roles.Dto;
using System.Collections.Generic;

namespace TOEICWED.Web.Models.Users;

public class UserListViewModel
{
    public IReadOnlyList<RoleDto> Roles { get; set; }
}
