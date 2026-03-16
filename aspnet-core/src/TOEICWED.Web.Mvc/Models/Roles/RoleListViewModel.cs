using TOEICWED.Roles.Dto;
using System.Collections.Generic;

namespace TOEICWED.Web.Models.Roles;

public class RoleListViewModel
{
    public IReadOnlyList<PermissionDto> Permissions { get; set; }
}
