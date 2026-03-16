using TOEICWED.Roles.Dto;
using System.Collections.Generic;

namespace TOEICWED.Web.Models.Common;

public interface IPermissionsEditViewModel
{
    List<FlatPermissionDto> Permissions { get; set; }
}